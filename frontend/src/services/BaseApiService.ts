import { apiRequest } from '../composables/useApi';

export abstract class BaseApiService<T> {
	protected basePath: string;

	constructor(basePath: string) {
		this.basePath = basePath;
	}

	async getAll(): Promise<T[]> {
		return apiRequest<T[]>(this.basePath);
	}

	async getById(id: number): Promise<T> {
		return apiRequest<T>(`${this.basePath}/${id}`);
	}

	async delete(id: number): Promise<void> {
		await apiRequest(`${this.basePath}/${id}`, { method: 'DELETE' });
	}

	protected async request<R = T>(method: string, path: string, body?: unknown): Promise<R> {
		return apiRequest<R>(`${this.basePath}${path}`, {
			method,
			headers: { 'Content-Type': 'application/json' },
			body: body ? JSON.stringify(body) : undefined,
		});
	}
}
