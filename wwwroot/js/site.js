// JS centralizado para peticiones al servidor con modales Bootstrap y SweetAlert2
// Cubre: crear, editar, detalle y eliminar en todas las vistas mediante data-attributes.

(function (window, $) {
	'use strict';

	// Referencia al modal compartido
	const modalEl = document.getElementById('appModal');
	const modal = modalEl ? new bootstrap.Modal(modalEl) : null;

	// Re-parsea validación unobtrusive cuando cargamos formularios por AJAX
	function parseUnobtrusive($container) {
		try {
			if ($ && $.validator && $.validator.unobtrusive) {
				$container.removeData('validator');
				$container.removeData('unobtrusiveValidation');
				$.validator.unobtrusive.parse($container);
			}
		} catch (_) { /* noop */ }
	}

	// Abre modal y carga contenido (formulario o detalle)
	async function openModal(url, title) {
		if (!modal) return;
		try {
			const html = await $.get(url);
			$('#appModalLabel').text(title || 'Formulario');
			const $body = $('#appModal .modal-body');
			$body.html(html);
			parseUnobtrusive($body);
			modal.show();
		} catch (err) {
			Swal.fire('Error', 'No se pudo cargar el contenido', 'error');
		}
	}

	// Envía el primer formulario dentro del modal vía AJAX
	async function submitModalForm() {
		const $form = $('#appModal .modal-body').find('form').first();
		if ($form.length === 0) { modal?.hide(); return; }
		try {
			// Si existe validación del lado del cliente y no es válido, evita submit
			if ($form.valid && !$form.valid()) return;
			const data = $form.serialize();
			const action = $form.attr('action');
			const method = ($form.attr('method') || 'post').toUpperCase();
			const res = await $.ajax({ url: action, method, data });
			if (res && res.success) {
				modal?.hide();
				Swal.fire('Éxito', res.message || 'Operación realizada', 'success');
				if (res.redirectUrl) window.location.href = res.redirectUrl; else window.location.reload();
			} else {
				// El servidor devolvió HTML con errores de validación; re-renderizar
				const $body = $('#appModal .modal-body');
				$body.html(res);
				parseUnobtrusive($body);
			}
		} catch (err) {
			Swal.fire('Error', 'No se pudo guardar', 'error');
		}
	}

	// Elimina con confirmación SweetAlert y POST AJAX
	async function deleteByUrl(url) {
		const result = await Swal.fire({
			title: '¿Eliminar?',
			text: 'Esta acción no se puede deshacer',
			icon: 'warning',
			showCancelButton: true,
			confirmButtonText: 'Sí, eliminar',
			cancelButtonText: 'Cancelar'
		});
		if (!result.isConfirmed) return;
		try {
			const res = await $.ajax({ url, method: 'POST' });
			if (res && res.success) {
				Swal.fire('Eliminado', res.message || 'El registro fue eliminado', 'success')
					.then(() => window.location.reload());
			} else {
				Swal.fire('Error', 'No se pudo eliminar', 'error');
			}
		} catch (err) {
			Swal.fire('Error', 'No se pudo eliminar', 'error');
		}
	}

	// API pública para usar desde las vistas si se requiere
	const AppCrud = {
		crear: (url, title) => openModal(url, title || 'Crear'),
		editar: (url, title) => openModal(url, title || 'Editar'),
		detalle: (url, title) => openModal(url, title || 'Detalle'),
		eliminar: (url) => deleteByUrl(url),
		submitModalForm
	};

	// Event delegation por atributos de datos
	$(document).on('click', '[data-modal-url]', function (e) {
		e.preventDefault();
		const url = $(this).data('modal-url');
		const title = $(this).data('modal-title');
		openModal(url, title);
	});

	$(document).on('click', '.js-modal-submit', function () {
		submitModalForm();
	});

	$(document).on('click', '[data-delete-url]', function (e) {
		e.preventDefault();
		const url = $(this).data('delete-url');
		deleteByUrl(url);
	});

	// Expone en window para uso opcional
	window.AppCrud = AppCrud;
})(window, window.jQuery);
