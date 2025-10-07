// ====================== Funciones auxiliares ======================
// Validación del formulario
function validateForm() {
    let isValid = true;
    $('.text-danger').text(''); 
    // Validar título
    if ($('#titulo').val().trim() === '') {
        $('#tituloError').text('El título es obligatorio');
        isValid = false;
    } 
    // Validar descripción
    if ($('#descripcion').val().trim() === '') {
        $('#descripcionError').text('La descripción es obligatoria');
        isValid = false;
    } 
    // Validar lenguajes
    if ($('#lenguaje').val().trim() === '') {
        $('#lenguajeError').text('Debes especificar al menos un lenguaje');
        isValid = false;
    } 
    // Validar URL
    const url = $('#repositorioUrl').val().trim();
    if (url === '') {
        $('#repositorioUrlError').text('La URL del repositorio es obligatoria');
        isValid = false;
    } else if (!isValidUrl(url)) {
        $('#repositorioUrlError').text('Ingresa una URL válida');
        isValid = false;
    }
    // Validar categoría
    if ($('#tipoTareaId').val() === '' || $('#tipoTareaId').val() === 0) {
        $('#tipoTareaIdError').text('Debes seleccionar una categoría');
        isValid = false;
    } 
    return isValid;
}

// Validar formato de URL
function isValidUrl(string) {
    try {
        new URL(string);
        return true;
    } catch (_) {
        return false;
    }
}

// Mostrar mensajes 
function showMessage(message, type) {
    const alertHtml = `
        <div class="alert alert-${type} alert-dismissible fade show" role="alert">
            ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </div>
    `;
    $('#messageContainer').html(alertHtml);

    setTimeout(() => {
        $('.alert').fadeOut('slow', function () {
            $(this).remove();
        });
    }, 5000);
}


//Cargar la tarea en el formulario
function setformData(task) { 
    $('#tareaId').val(task.TareaId || '');
    $('#titulo').val(task.Titulo || '');
    $('#descripcion').val(task.Descripcion || '');
    $('#repositorioUrl').val(task.RepositorioURL || '');
    $('#tipoTareaId').val(task.TipoTareaId || '');

    // Manejar lenguajes
    if (task.Lenguaje) {
        if (Array.isArray(task.Lenguaje)) {
            $('#lenguaje').val(task.Lenguaje.join(', ') || '');
        } else {
            $('#lenguaje').val(task.Lenguaje || '');
        }
    }
}