const express = require('express')
const app = express()
const PORT = process.env.PORT || 3000
const BACKEND_URL = process.env.BACKEND_URL || 'http://localhost:5000'

app.get('/', (req, res) => {
  res.json({
    app: 'frontend',
    environment: process.env.NODE_ENV || 'development',
    message: 'Frontend is running'
  })
})

// Health check — used by k8s readinessProbe and livenessProbe
app.get('/health', (req, res) => {
  res.status(200).json({ status: 'healthy' })
})

// Test internal connection to backend via cluster DNS
app.get('/api/test', async (req, res) => {
  try {
    const response = await fetch(`${BACKEND_URL}/health`)
    const data = await response.json()
    res.json({
      frontend: 'ok',
      backend: data,
      backendUrl: BACKEND_URL
    })
  } catch (err) {
    res.status(500).json({ error: 'Cannot reach backend', detail: err.message })
  }
})

app.listen(PORT, () => {
  console.log(`Frontend running on port ${PORT}`)
  console.log(`Backend URL: ${BACKEND_URL}`)
})
