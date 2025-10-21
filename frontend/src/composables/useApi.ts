import { buildUrl, ApiConfig } from '../config/api.config';
import { getErrorMessage } from '../utils/errors';

export async function apiRequest<T>(path: string, options: RequestInit = {}): Promise<T> {
	const url = buildUrl(path);

	const res = await fetch(url, {
		...options,
		headers: {
			...ApiConfig.defaultHeaders,
			...options.headers,
		},
	});

	let data: unknown = null;
	try {
		data = await res.json();
	} catch {
		/* ignore body parse errors */
	}

	if (!res.ok) throw new Error(getErrorMessage(data) || res.statusText);
	return data as T;
}
