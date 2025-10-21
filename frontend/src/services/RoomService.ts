import { BaseApiService } from './BaseApiService';
import type { Room } from '../types/models';

export class RoomService extends BaseApiService<Room> {
	constructor() {
		super('/rooms');
	}

	async create(payload: Pick<Room, 'name' | 'capacity' | 'pricePerNight'>): Promise<Room> {
		return this.request<Room>('POST', '', payload);
	}

	async update(id: number, payload: Partial<Room>): Promise<Room> {
		return this.request<Room>('PUT', `/${id}`, payload);
	}
}

export const roomService = new RoomService();
