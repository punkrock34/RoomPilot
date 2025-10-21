import { BaseApiService } from './BaseApiService';
import type { Booking } from '../types/models';

export class BookingService extends BaseApiService<Booking> {
	constructor() {
		super('/bookings');
	}

	async create(payload: Omit<Booking, 'id'>): Promise<Booking> {
		return this.request<Booking>('POST', '', payload);
	}

	async checkAvailability(params: {
		roomId: number;
		start: string;
		end: string;
	}): Promise<{ available: boolean }> {
		const query = new URLSearchParams({
			roomId: String(params.roomId),
			start: params.start,
			end: params.end,
		}).toString();
		return this.request<{ available: boolean }>('GET', `/availability?${query}`);
	}
}

export const bookingService = new BookingService();
