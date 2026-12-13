import { Link } from 'react-router-dom'
import Logo from '../components/Logo'

interface UnderConstructionPageProps {
  title?: string
  requirement?: string
  isPublic?: boolean
}

function UnderConstructionPage({
  title = 'En construcción',
  requirement = '',
  isPublic = false
}: UnderConstructionPageProps) {
  return (
    <section className={`en-construccion ${isPublic ? 'en-construccion--publica' : ''}`}>
      {isPublic && <Logo />}
      <h1>{title}</h1>
      <p className="texto-suave">Vista pendiente de integración ({requirement}).</p>
      <Link to={isPublic ? '/login' : '/inicio'} className="boton boton--primario">
        Volver
      </Link>
    </section>
  )
}

export default UnderConstructionPage
