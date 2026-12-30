import { useEffect, useState } from "react";
import "./index.css";

type ApiStatus = "checking" | "connected" | "unavailable";

export function App() {
  const [status, setStatus] = useState<ApiStatus>("checking");

  useEffect(() => {
    fetch("/api/health")
      .then((res) => setStatus(res.ok ? "connected" : "unavailable"))
      .catch(() => setStatus("unavailable"));
  }, []);

  return (
    <main>
      <h1>Helpdesk</h1>
      <p>API: {status}</p>
    </main>
  );
}
