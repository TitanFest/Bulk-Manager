import { useEffect, useState } from 'react'

type Negocio = {
  id: number
  nombre: string
}

function App() {
  const [negocios, setNegocios] = useState<Negocio[]>([])
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    fetch('/api/negocios')
      .then((res) => {
        if (!res.ok) throw new Error(`Error ${res.status}`)
        return res.json()
      })
      .then(setNegocios)
      .catch((e: Error) => setError(e.message))
  }, [])

  return (
    <main style={{ padding: '2rem' }}>
      <h1>Bulk Manager</h1>
      {error && <p>No se pudo cargar: {error}</p>}
      <ul>
        {negocios.map((n) => (
          <li key={n.id}>{n.nombre}</li>
        ))}
      </ul>
    </main>
  )
}

export default App