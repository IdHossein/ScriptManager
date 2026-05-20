using System.IO;
using Microsoft.Data.Sqlite;
using ScriptManager.Models;

namespace ScriptManager.Data;

public class Database
{
    private readonly string _cs;

    private static readonly string[] _palette =
    [
        "#E53935", "#43A047", "#1E88E5", "#FB8C00", "#FDD835",
        "#B71C1C", "#1B5E20", "#0D47A1", "#E65100", "#F57F17",
        "#AB47BC", "#2E7D32", "#00695C", "#4527A0", "#00838F",
        "#F06292", "#7E57C2", "#26C6DA", "#78909C", "#37474F",
    ];

    public Database()
    {
        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ScriptManager");
        Directory.CreateDirectory(dir);
        _cs = $"Data Source={Path.Combine(dir, "scripts.db")}";
        Init();
        Seed();
    }

    // ── helpers ──────────────────────────────────────────────────────────

    private SqliteConnection Open()
    {
        var conn = new SqliteConnection(_cs);
        conn.Open();
        return conn;
    }

    private void Exec(string sql, Action<SqliteCommand>? bind = null)
    {
        using var conn = Open();
        using var cmd  = conn.CreateCommand();
        cmd.CommandText = sql;
        bind?.Invoke(cmd);
        cmd.ExecuteNonQuery();
    }

    // col order: 0=id 1=name 2=desc 3=code 4=lang 5=tags 6=color 7=created 8=updated 9=usage
    private static Script Map(SqliteDataReader r) => new()
    {
        Id          = r.GetInt32(0),
        Name        = r.GetString(1),
        Description = r.IsDBNull(2) ? "" : r.GetString(2),
        Code        = r.GetString(3),
        Language    = r.IsDBNull(4) ? "Other" : r.GetString(4),
        Tags        = r.IsDBNull(5) ? "" : r.GetString(5),
        Color       = r.IsDBNull(6) ? "#E53935" : r.GetString(6),
        CreatedAt   = DateTime.Parse(r.IsDBNull(7) ? DateTime.Now.ToString() : r.GetString(7)),
        UpdatedAt   = DateTime.Parse(r.IsDBNull(8) ? DateTime.Now.ToString() : r.GetString(8)),
        UsageCount  = r.GetInt32(9),
    };

    // ── init ─────────────────────────────────────────────────────────────

    private void Init()
    {
        Exec("""
            CREATE TABLE IF NOT EXISTS scripts (
                id          INTEGER PRIMARY KEY AUTOINCREMENT,
                name        TEXT NOT NULL,
                description TEXT DEFAULT '',
                code        TEXT NOT NULL,
                language    TEXT DEFAULT 'Other',
                tags        TEXT DEFAULT '',
                color       TEXT DEFAULT '#E53935',
                created_at  TEXT,
                updated_at  TEXT,
                usage_count INTEGER DEFAULT 0
            )
            """);

        // migration: add color column to existing databases that don't have it
        try { Exec("ALTER TABLE scripts ADD COLUMN color TEXT DEFAULT '#E53935'"); }
        catch { /* column already exists — ignore */ }
    }

    private void Seed()
    {
        using var conn = Open();
        using var cmd  = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM scripts";
        if ((long)(cmd.ExecuteScalar() ?? 0L) > 0) return;

        var samples = new[]
        {
            ("Git Push All",           "Add, commit and push in one command",
             "Bash",       "git, deploy",      "#E53935",
             "git add -A && git commit -m \"$1\" && git push"),

            ("Python Virtual Env",     "Create and activate a Python venv",
             "PowerShell",  "python, venv",    "#43A047",
             "python -m venv .venv\n.venv\\Scripts\\Activate.ps1\npip install --upgrade pip"),

            ("Kill Port",              "Find and kill process on a port",
             "PowerShell",  "network, port",   "#1E88E5",
             "$port = 8000\n$p = (Get-NetTCPConnection -LocalPort $port -EA SilentlyContinue).OwningProcess\nif ($p) { Stop-Process -Id $p -Force; Write-Host \"Port $port freed.\" }\nelse { Write-Host \"Nothing on port $port.\" }"),

            ("Docker Cleanup",         "Remove unused Docker containers, images and volumes",
             "Bash",        "docker, devops",  "#FB8C00",
             "docker container prune -f\ndocker image prune -a -f\ndocker volume prune -f\necho 'Docker cleaned!'"),

            ("Quick HTTP Server",      "Spin up a simple HTTP server with Python",
             "Python",      "http, server",    "#AB47BC",
             "import http.server, socketserver\nPORT = 8080\nwith socketserver.TCPServer(('', PORT), http.server.SimpleHTTPRequestHandler) as s:\n    print(f'http://localhost:{PORT}')\n    s.serve_forever()"),

            ("Find Large Files",       "List files larger than 100 MB on C drive",
             "PowerShell",  "disk, search",    "#F06292",
             "Get-ChildItem C:\\ -Recurse -EA SilentlyContinue | Where-Object Length -gt 100MB | Sort-Object Length -Desc | Select FullName,@{N='MB';E={[math]::Round($_.Length/1MB,1)}} | Format-Table -Auto"),

            ("SQL Table Size",         "Get the size of all tables in SQL Server",
             "SQL",         "sql, database",   "#26C6DA",
             "SELECT t.name AS TableName,\n       SUM(a.total_pages) * 8 AS TotalKB\nFROM sys.tables t\nJOIN sys.indexes i ON t.object_id = i.object_id\nJOIN sys.partitions p ON i.object_id = p.object_id AND i.index_id = p.index_id\nJOIN sys.allocation_units a ON p.partition_id = a.container_id\nGROUP BY t.name\nORDER BY TotalKB DESC;"),
        };

        foreach (var (name, desc, lang, tags, color, code) in samples)
            Add(new Script { Name = name, Description = desc, Language = lang,
                             Tags = tags, Color = color, Code = code });
    }

    // ── public CRUD ──────────────────────────────────────────────────────

    private const string _sel =
        "SELECT id,name,description,code,language,tags,color,created_at,updated_at,usage_count FROM scripts";

    public List<Script> GetAll(string? query = null, string? language = null)
    {
        var sql     = _sel + " WHERE 1=1";
        var results = new List<Script>();

        using var conn = Open();
        using var cmd  = conn.CreateCommand();

        if (!string.IsNullOrWhiteSpace(query))
        {
            sql += " AND (name LIKE $q OR description LIKE $q OR tags LIKE $q OR code LIKE $q)";
            cmd.Parameters.AddWithValue("$q", $"%{query}%");
        }
        if (!string.IsNullOrWhiteSpace(language))
        {
            sql += " AND language = $lang";
            cmd.Parameters.AddWithValue("$lang", language);
        }
        sql += " ORDER BY usage_count DESC, updated_at DESC";
        cmd.CommandText = sql;

        using var r = cmd.ExecuteReader();
        while (r.Read()) results.Add(Map(r));
        return results;
    }

    public Script? GetById(int id)
    {
        using var conn = Open();
        using var cmd  = conn.CreateCommand();
        cmd.CommandText = _sel + " WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", id);
        using var r = cmd.ExecuteReader();
        return r.Read() ? Map(r) : null;
    }

    public void Add(Script s)
    {
        var now = DateTime.Now.ToString("o");
        Exec(
            "INSERT INTO scripts (name,description,code,language,tags,color,created_at,updated_at) VALUES ($n,$d,$c,$l,$t,$col,$ca,$ua)",
            cmd =>
            {
                cmd.Parameters.AddWithValue("$n",   s.Name);
                cmd.Parameters.AddWithValue("$d",   s.Description);
                cmd.Parameters.AddWithValue("$c",   s.Code);
                cmd.Parameters.AddWithValue("$l",   s.Language);
                cmd.Parameters.AddWithValue("$t",   s.Tags);
                cmd.Parameters.AddWithValue("$col", s.Color);
                cmd.Parameters.AddWithValue("$ca",  now);
                cmd.Parameters.AddWithValue("$ua",  now);
            });
    }

    public void Update(Script s)
    {
        Exec(
            "UPDATE scripts SET name=$n,description=$d,code=$c,language=$l,tags=$t,color=$col,updated_at=$ua WHERE id=$id",
            cmd =>
            {
                cmd.Parameters.AddWithValue("$n",   s.Name);
                cmd.Parameters.AddWithValue("$d",   s.Description);
                cmd.Parameters.AddWithValue("$c",   s.Code);
                cmd.Parameters.AddWithValue("$l",   s.Language);
                cmd.Parameters.AddWithValue("$t",   s.Tags);
                cmd.Parameters.AddWithValue("$col", s.Color);
                cmd.Parameters.AddWithValue("$ua",  DateTime.Now.ToString("o"));
                cmd.Parameters.AddWithValue("$id",  s.Id);
            });
    }

    public void UpdateColor(int id, string color) =>
        Exec("UPDATE scripts SET color=$col WHERE id=$id",
             cmd =>
             {
                 cmd.Parameters.AddWithValue("$col", color);
                 cmd.Parameters.AddWithValue("$id",  id);
             });

    public void Delete(int id) =>
        Exec("DELETE FROM scripts WHERE id=$id",
             cmd => cmd.Parameters.AddWithValue("$id", id));

    public void IncrementUsage(int id) =>
        Exec("UPDATE scripts SET usage_count = usage_count + 1 WHERE id=$id",
             cmd => cmd.Parameters.AddWithValue("$id", id));

    public int TotalCount()
    {
        using var conn = Open();
        using var cmd  = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM scripts";
        return (int)(long)(cmd.ExecuteScalar() ?? 0L);
    }
}
