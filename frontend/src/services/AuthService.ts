import { User } from '../types/models';
import { BaseApiService } from './BaseApiService';

export class AuthService extends BaseApiService<User> {
	constructor() {
		super('/auth');
	}

	async getCurrentUser() {
		return this.request<User>('GET', '/me');
	}

	async login(credentials: { email: string; password: string; remember: boolean }) {
		return this.request<User>('POST', '/login', credentials);
	}

	async register(payload: { name: string; email: string; password: string }) {
		return this.request('POST', '/register', payload);
	}

	async logout() {
		await this.request('POST', '/logout');
	}
}

export const authService = new AuthService();
