import { BaseApiService } from './BaseApiService';
import type { User } from '../types/models';

export class UserService extends BaseApiService<User> {
	constructor() {
		super('/users');
	}

	async create(payload: Pick<User, 'name' | 'email' | 'password' | 'role'>): Promise<User> {
		return this.request<User>('POST', '', payload);
	}

	async update(id: number, payload: Partial<User>): Promise<User> {
		return this.request<User>('PUT', `/${id}`, payload);
	}
}

export const userService = new UserService();
