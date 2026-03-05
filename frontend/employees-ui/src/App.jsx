import { useState } from "react";

function App() {
  const [result, setResult] = useState(null);
  const [loading, setLoading] = useState(false);

  const handleUpload = async (e) => {
    const file = e.target.files[0];
    if (!file) return;

    const formData = new FormData();
    formData.append("file", file);

    setLoading(true);

    try {
      const response = await fetch("http://localhost:5132/api/employees/upload", {
        method: "POST",
        body: formData
      });

      const data = await response.json();
      setResult(data);
    } catch {
      alert("Upload failed");
    }

    setLoading(false);
  };

  return (
    <div className="container">
      <div className="card">

        <h2 className="title">Employee Pair Finder</h2>

        <input
          type="file"
          onChange={handleUpload}
          className="file-input"
        />

        {loading && <div className="loading">Processing...</div>}

        {result && (
          <div className="result-section">

            <h3>
              Employees {result.employee1} & {result.employee2}
            </h3>

            <p className="total-days">
              Total Days Worked: {result.totalDaysWorked}
            </p>

            <table className="table">
              <thead>
                <tr>
                  <th>Employee 1</th>
                  <th>Employee 2</th>
                  <th>Project</th>
                  <th>Days</th>
                </tr>
              </thead>

              <tbody>
                {result.projects.map((p, index) => (
                  <tr key={index}>
                    <td>{p.employee1}</td>
                    <td>{p.employee2}</td>
                    <td>{p.projectId}</td>
                    <td>{p.daysWorked}</td>
                  </tr>
                ))}
              </tbody>
            </table>

          </div>
        )}

      </div>

      <style>{`
        .container{
          padding:40px;
          font-family: Arial, sans-serif;
          background:#f5f7fb;
          min-height:100vh;
        }

        .card{
          background:white;
          border-radius:20px;
          padding:30px;
          max-width:900px;
          margin:auto;
          box-shadow:0 6px 25px rgba(0,0,0,0.08);
        }

        .title{
          margin-bottom:25px;
        }

        .file-input{
          margin-bottom:20px;
        }

        .loading{
          color:#555;
          margin-bottom:15px;
        }

        .result-section{
          margin-top:30px;
        }

        .total-days{
          font-weight:bold;
          margin-bottom:20px;
        }

        .table{
          width:100%;
          border-collapse:collapse;
        }

        .table th,
        .table td{
          border:1px solid #eee;
          padding:10px;
          text-align:left;
        }

        .table th{
          background:#fafafa;
        }
      `}</style>

    </div>
  );
}

export default App;