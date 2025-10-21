import { ref } from 'vue';

export function useAlert() {
	const alert = ref({
		visible: false,
		message: '',
		type: 'info' as 'success' | 'error' | 'info' | 'warning',
	});

	function show(message: string, type: 'success' | 'error' | 'info' | 'warning' = 'info') {
		alert.value = { visible: true, message, type };
		setTimeout(() => (alert.value.visible = false), 3000);
	}

	return { alert, show };
}
