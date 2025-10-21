import { BaseApiService } from './BaseApiService';

interface LoginResponse {
	token: string;
	user: { id: number; name: string; email: string; role: string };
}

export class AuthService extends BaseApiService<LoginResponse> {
	constructor() {
		super('/auth');
	}

	async login(credentials: { email: string; password: string; remember: boolean }) {
		return this.request<LoginResponse>('POST', '/login', credentials);
	}

	async register(payload: { name: string; email: string; password: string }) {
		return this.request('POST', '/register', payload);
	}

	async logout() {
		await this.request('POST', '/logout');
	}
}

export const authService = new AuthService();
