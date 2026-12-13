import type { InputHTMLAttributes, ReactNode } from 'react'
import ErrorMessage from './ErrorMessage'
import Tooltip from './Tooltip'

export interface FormFieldProps extends InputHTMLAttributes<HTMLInputElement> {
  id: string
  label?: string
  helpText?: string
  error?: string
  action?: ReactNode
}

function FormField({ id, label, helpText, error, action, ...inputProps }: FormFieldProps) {
  const errorId = `${id}-error`

  return (
    <div className="campo">
      <div className="campo__encabezado">
        <label htmlFor={id}>{label ?? ''}</label>
        {helpText && <Tooltip texto={helpText} />}
      </div>
      <div className={`campo__control ${error ? 'campo__control--error' : ''}`}>
        <input
          id={id}
          aria-invalid={Boolean(error)}
          aria-describedby={error ? errorId : undefined}
          {...inputProps}
        />
        {action}
      </div>
      <ErrorMessage message={error} id={errorId} />
    </div>
  )
}

export default FormField
