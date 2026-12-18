import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react(), tailwindcss()],
  // Fixed port: it must match Cors:AllowedOrigins in the API's appsettings.json.
  server: { port: 5173, strictPort: true },
})
