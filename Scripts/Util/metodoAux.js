// ====================== Funciones auxiliares ======================

// Método encargado de retornar el/los lenguajes de programación de la tarea
function getLenguajes(task) {
    // Si Lenguaje existe, es un array y tiene elementos
    // Une todos los lenguajes en un string separados por coma
    if (task.Lenguaje && Array.isArray(task.Lenguaje) && task.Lenguaje.length > 0) {
        return task.Lenguaje.join(', ');
    }
    // Si Lenguaje es un string válido (no vacío)
    else if (typeof task.Lenguaje === 'string' && task.Lenguaje.trim() !== '') {
        return task.Lenguaje;
    }
    // Si no cumple lo anterior, se devuelve por defecto
    return 'No especificado';
}

// Genera y retorna estrellas de calificación en HTML usando Bootstrap Icons
function getRatingStars(rating) {
    let stars = '';
    // Itera de 1 a 5 (máximo 5 estrellas)
    for (let i = 1; i <= 5; i++) {
        if (i <= rating) {
            // Estrella llena si la posición es menor o igual al rating
            stars += '<i class="bi bi-star-fill text-warning"></i>';
        } else if (i - 0.5 <= rating) {
            // Estrella media si el rating tiene decimales (ejemplo: 3.5)
            stars += '<i class="bi bi-star-half text-warning"></i>';
        } else {
            // Estrella vacía si no alcanza la puntuación
            stars += '<i class="bi bi-star text-warning"></i>';
        }
    } 
    return stars;
}

// Formatea una fecha a un formato legible en español
function formatDate(dateString) {
    // Si no se recibe fecha, retorna un texto genérico
    if (!dateString) return 'Fecha desconocida';

    // Manejo de formato especial usado por .NET: "/Date(timestamp)/"
    if (dateString.indexOf('/Date(') === 0) {
        // Extrae el número (timestamp en milisegundos)
        const timestamp = parseInt(dateString.match(/\d+/)[0]);
        const date = new Date(timestamp);
        // Devuelve la fecha con día, mes (nombre) y año en español
        return date.toLocaleDateString('es-ES', {
            year: 'numeric',
            month: 'long',
            day: 'numeric'
        });
    }

    // Manejo de formato estándar ISO (ejemplo: 2025-10-02T20:00:00Z)
    try {
        const date = new Date(dateString);
        return date.toLocaleDateString('es-ES', {
            year: 'numeric',
            month: 'long',
            day: 'numeric'
        });
    } catch (e) {
        // Si no se puede parsear, se devuelve tal cual
        return dateString;
    }
} 

// Corta un texto demasiado largo y agrega "..." al final
function truncateText(text, length) {
    if (!text) return '';
    if (text.length <= length) return text;
    return text.substring(0, length) + '...';
}

// Escapa caracteres especiales para evitar que se interpreten como HTML
// Útil para prevenir ataques XSS (inyección de código en la vista)
function escapeHtml(text) {
    if (text === null || text === undefined) return '';
    text = String(text);

    // Diccionario de reemplazo: carácter peligroso -> entidad HTML segura
    const map = {
        '&': '&amp;',
        '<': '&lt;',
        '>': '&gt;',
        '"': '&quot;',
        "'": '&#039;'
    };
    return text.replace(/[&<>"']/g, m => map[m]);
}