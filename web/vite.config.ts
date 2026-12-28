import react from '@vitejs/plugin-react'
import { defineConfig } from 'vitest/config'

export default defineConfig({
  plugins: [react()],
  server: {
    // Forward API calls to ASP.NET Core so the browser sees one origin (no CORS needed locally).
    proxy: { '/api': 'http://localhost:5141' },
  },
  test: { environment: 'jsdom' },
})
