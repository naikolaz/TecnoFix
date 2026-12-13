export interface ErrorMessageProps {
  message?: string
  id?: string
}

function ErrorMessage({ message, id }: ErrorMessageProps) {
  if (!message) return null

  return (
    <p className="error-message" id={id} role="alert">
      {message}
    </p>
  )
}

export default ErrorMessage
