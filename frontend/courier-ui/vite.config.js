import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

export default defineConfig({
  plugins: [react()],

  server: {
    proxy: {
      // Proxy all /api/* requests to the ASP.NET API Gateway.
      // This avoids CORS preflight failures and accepts the self-signed cert.
      "/api": {
        target:        "https://localhost:44399",
        changeOrigin:  true,
        secure:        false,   // accept self-signed TLS cert in local dev
      },
    },
  },
});
