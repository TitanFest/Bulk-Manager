import { useEffect, useState } from 'react'

type Acceso = { negocioId: number; negocio: string; rol: string }
type Usuario = { id: string; email: string; nombreCompleto: string; negocios: Acceso[] }
type Categoria = { id: number; nombre: string }

async function obtenerUsuario(): Promise<Usuario | null> {
  const res = await fetch('/api/auth/me')
  return res.ok ? res.json() : null
}

function App() {
  const [usuario, setUsuario] = useState<Usuario | null>(null)
  const [cargando, setCargando] = useState(true)
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [negocioElegido, setNegocioElegido] = useState<number | null>(null)
  const [categorias, setCategorias] = useState<Categoria[]>([])

  // Si el usuario no eligió negocio, usamos el primero al que tiene acceso
  const negocioActual = negocioElegido ?? usuario?.negocios[0]?.negocioId ?? null

  // Al abrir la página, comprobar si ya hay una sesión iniciada
  useEffect(() => {
    obtenerUsuario()
      .then(setUsuario)
      .catch(() => setUsuario(null))
      .finally(() => setCargando(false))
  }, [])

  // Cada vez que cambia el negocio, cargar sus categorías
  useEffect(() => {
    if (negocioActual === null || !Number.isInteger(negocioActual)) return

    fetch(`/api/negocios/${encodeURIComponent(negocioActual)}/categorias`)
      .then((res) => (res.ok ? res.json() : []))
      .then(setCategorias)
      .catch(() => setCategorias([]))
  }, [negocioActual])

  async function iniciarSesion(e: React.SyntheticEvent) {
    e.preventDefault()
    setError(null)

    try {
      const res = await fetch('/api/auth/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email, password }),
      })

      if (!res.ok) {
        setError('Correo o clave incorrectos.')
        return
      }

      setPassword('')
      setUsuario(await obtenerUsuario())
    } catch {
      setError('No se pudo conectar con el servidor.')
    }
  }

  async function cerrarSesion() {
    try {
      await fetch('/api/auth/logout', { method: 'POST' })
    } finally {
      setUsuario(null)
      setNegocioElegido(null)
      setCategorias([])
    }
  }

  if (cargando) return <p style={{ padding: '2rem' }}>Cargando...</p>

  if (!usuario) {
    return (
      <main style={{ padding: '2rem', maxWidth: 360 }}>
        <h1>Bulk Manager</h1>
        <form onSubmit={iniciarSesion} style={{ display: 'grid', gap: '0.75rem' }}>
          <input
            type="email"
            placeholder="Correo"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            required
          />
          <input
            type="password"
            placeholder="Clave"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            required
          />
          <button type="submit">Entrar</button>
          {error && <p>{error}</p>}
        </form>
      </main>
    )
  }

  return (
    <main style={{ padding: '2rem' }}>
      <h1>Bulk Manager</h1>
      <p>
        {usuario.email} <button onClick={cerrarSesion}>Salir</button>
      </p>

      <label>
        Negocio:{' '}
        <select
          value={negocioActual ?? ''}
          onChange={(e) => setNegocioElegido(Number(e.target.value))}
        >
          {usuario.negocios.map((n) => (
            <option key={n.negocioId} value={n.negocioId}>
              {n.negocio}
            </option>
          ))}
        </select>
      </label>

      <h2>Categorías</h2>
      <ul>
        {categorias.map((c) => (
          <li key={c.id}>{c.nombre}</li>
        ))}
      </ul>
    </main>
  )
}

export default App