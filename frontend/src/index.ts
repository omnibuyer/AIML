import { serve } from "bun";
import index from "./index.html";

const apiTarget = process.env.API_PROXY_TARGET ?? "http://localhost:5155";

/** Forwards an /api request to the backend, so the browser stays on one origin. */
async function proxyToApi(req: Request): Promise<Response> {
  const { pathname, search } = new URL(req.url);
  const headers = new Headers(req.headers);
  headers.delete("host");

  try {
    return await fetch(new URL(pathname + search, apiTarget), {
      method: req.method,
      headers,
      body: req.body,
      redirect: "manual",
      // Pass compressed bodies through untouched so they match their headers.
      decompress: false,
    });
  } catch (error) {
    console.error(`API proxy failed for ${req.method} ${pathname}:`, error);
    return Response.json({ title: "The API is unavailable." }, { status: 502 });
  }
}

const server = serve({
  port: Number(process.env.PORT ?? 3000),
  routes: {
    "/api/*": proxyToApi,
    // Everything else is handled by the React app.
    "/*": index,
  },
  development: process.env.NODE_ENV !== "production" && {
    hmr: true,
    console: true,
  },
});

console.log(`Frontend running at ${server.url} (API: ${apiTarget})`);
