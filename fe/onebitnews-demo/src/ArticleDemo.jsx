import { useEffect, useState } from "react";
const stageMap = {
  0: "Draft",
  1: "Submitted",
  2: "Review",
  3: "Revision",
  4: "Accepted",
  5: "Rejected",
  6: "Published",
};
const getStageStyle = (stage) => {
  switch (stage) {
    case 0: // Draft
      return { color: "#555", border: "1px solid #999" };
    case 1: // Submitted
      return { color: "#1976d2", border: "1px solid #1976d2" };
    case 2: // Review
      return { color: "#f57c00", border: "1px solid #f57c00" };
    case 3: // Revision
      return { color: "#7b1fa2", border: "1px solid #7b1fa2" };
    case 4: // Accepted
      return { color: "#2e7d32", border: "1px solid #2e7d32" };
    case 5: // Rejected
      return { color: "#d32f2f", border: "1px solid #d32f2f" };
    case 6: // Published
      return { color: "#00695c", border: "1px solid #00695c" };
    default:
      return { color: "black", border: "1px solid black" };
  }
};

const BASE = "https://localhost:7182/api/articles";

export default function ArticleDemo() {
  const [articles, setArticles] = useState([]);
  const [title, setTitle] = useState("");
  const [scope, setScope] = useState("");
  const [logs, setLogs] = useState([]);
  const [selected, setSelected] = useState(null);
  const [loading, setLoading] = useState(false);

  const log = (msg) => {
    setLogs((prev) => [...prev, `[${new Date().toLocaleTimeString()}] ${msg}`]);
  };

  // 🔥 LOAD LIST
  const loadArticles = async () => {
    try {
      const res = await fetch(`${BASE}/read`);
      const data = await res.json();
      setArticles(data);
      // eslint-disable-next-line no-unused-vars
    } catch (err) {
      log("❌ Failed to load articles");
    }
  };

  // 🔥 GET DETAIL
  const getDetail = async (id) => {
    try {
      const res = await fetch(`${BASE}/read/${id}`);
      const data = await res.json();
      setSelected(data);
    } catch {
      log("❌ Failed to load detail");
    }
  };

  useEffect(() => {
    loadArticles();
  }, []);

  // 🔥 CREATE
  const createArticle = async () => {
    if (!title) return alert("Title required");

    try {
      setLoading(true);

      const res = await fetch(BASE, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify({ title, scope }),
      });

      const data = await res.json();

      log(`📝 Article created: ${data.articleId}`);

      setTitle("");
      setScope("");

      await loadArticles();
    } catch {
      log("❌ Create failed");
    } finally {
      setLoading(false);
    }
  };

  // 🔥 SUBMIT
  const submitArticle = async (id) => {
    try {
      setLoading(true);

      log(`🚀 Submitting article ${id}...`);

      await fetch(`${BASE}/${id}/submit`, {
        method: "POST",
      });

      log("📤 Event pushed to Outbox");

      // Fake async flow (demo cực rõ)
      setTimeout(() => log("📨 Sending email to Editor..."), 500);
      setTimeout(() => log("📨 Sending email to Author..."), 1000);
      setTimeout(() => log("✅ All notifications completed"), 1500);

      await loadArticles();
    } catch {
      log("❌ Submit failed");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div style={{ padding: 20, fontFamily: "Arial" }}>
      <h1>🚀 OneBit News Outbox Demo</h1>

      <div style={{ display: "flex", gap: 20 }}>
        {/* LEFT */}
        <div style={{ width: "60%" }}>
          {/* CREATE */}
          <div
            style={{
              border: "1px solid #ddd",
              padding: 15,
              borderRadius: 10,
              marginBottom: 20,
            }}
          >
            <h2>Create Article</h2>

            <input
              style={{ width: "100%", padding: 8, marginBottom: 10 }}
              placeholder="Title"
              value={title}
              onChange={(e) => setTitle(e.target.value)}
            />

            <textarea
              style={{ width: "100%", padding: 8, marginBottom: 10 }}
              placeholder="Scope"
              value={scope}
              onChange={(e) => setScope(e.target.value)}
            />

            <button onClick={createArticle} disabled={loading}>
              {loading ? "Processing..." : "Create"}
            </button>
          </div>

          {/* TABLE */}
          <h2>Articles List</h2>

          <table
            border="1"
            cellPadding="8"
            style={{
              width: "100%",
              borderCollapse: "collapse",
              textAlign: "left",
            }}
          >
            <thead style={{ background: "#f5f5f5" }}>
              <tr>
                <th>Title</th>
                <th>Stage</th>
                <th>ID</th>
                <th>Action</th>
              </tr>
            </thead>

            <tbody>
              {articles.map((a) => (
                <tr key={a.id}>
                  <td>{a.title}</td>
                  <td>
                    <span
                      style={{
                        ...getStageStyle(a.currentStage),
                        padding: "4px 10px",
                        borderRadius: "12px",
                        fontWeight: "bold",
                        display: "inline-block",
                        fontSize: "12px",
                      }}
                    >
                      {stageMap[a.currentStage] || "Unknown"}
                    </span>
                  </td>

                  <td style={{ fontSize: 12 }}>{a.id}</td>

                  <td>
                    <button onClick={() => getDetail(a.id)}>View</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        {/* RIGHT */}
        <div style={{ width: "40%" }}>
          {/* DETAIL */}
          <div
            style={{
              border: "1px solid #ddd",
              padding: 15,
              borderRadius: 10,
              marginBottom: 20,
            }}
          >
            <h2>Article Detail</h2>

            {selected ? (
              <>
                <p>
                  <b>Title:</b> {selected.title}
                </p>
                <p>
                  <b>ID:</b> {selected.id}
                </p>
                <p>
                  <b>Scope:</b> {selected.scope}
                </p>

                <button
                  onClick={() => submitArticle(selected.id)}
                  disabled={loading}
                >
                  {loading ? "Processing..." : "Submit"}
                </button>
              </>
            ) : (
              <p>Select an article...</p>
            )}
          </div>

          {/* LOG */}
          <div>
            <h2>Process Logs</h2>

            <div
              style={{
                height: 300,
                overflow: "auto",
                background: "black",
                color: "lime",
                padding: 10,
                borderRadius: 10,
                fontSize: 13,
              }}
            >
              {logs.map((l, i) => (
                <div key={i}>{l}</div>
              ))}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
