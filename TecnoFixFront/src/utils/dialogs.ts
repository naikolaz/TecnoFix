import Swal from 'sweetalert2';

interface ConfirmationOptions {
  title?: string;
  message?: string;
  confirmButtonText?: string;
  cancelButtonText?: string;
}

export const showConfirmationDialog = async ({
  title = '¿Confirmar acción?',
  message,
  confirmButtonText = 'Sí, continuar',
  cancelButtonText = 'Cancelar'
}: ConfirmationOptions): Promise<boolean> => {
  const result = await Swal.fire({
    title,
    text: message,
    icon: 'warning',
    showCancelButton: true,
    confirmButtonColor: '#0056b3',
    cancelButtonColor: '#6c757d',
    confirmButtonText,
    cancelButtonText,
    reverseButtons: true,
    focusCancel: true
  });

  return result.isConfirmed;
};

export const showSuccessDialog = (title: string, message?: string) => {
  Swal.fire({
    title,
    text: message,
    icon: 'success',
    confirmButtonColor: '#0056b3'
  });
};

export const showErrorDialog = (title: string, message?: string) => {
  Swal.fire({
    title,
    text: message,
    icon: 'error',
    confirmButtonColor: '#0056b3'
  });
};
