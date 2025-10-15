import { ref } from 'vue';

export function usePageLoader<T>(fetchFn: () => Promise<T>) {
	const loading = ref(true);
	const data = ref<T | null>(null);
	const error = ref<string | null>(null);

	async function load() {
		loading.value = true;
		error.value = null;
		try {
			data.value = await fetchFn();
		} catch (err) {
			console.error(err);
			error.value = (err as Error).message ?? 'Unexpected error';
		} finally {
			loading.value = false;
		}
	}

	return { loading, data, error, load };
}
