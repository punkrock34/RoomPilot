import { BaseApiService } from './BaseApiService';
import type { Booking } from '../types/models';

export class BookingService extends BaseApiService<Booking> {
	constructor() {
		super('/bookings');
	}

	async create(
		payload: Pick<Booking, 'userId' | 'roomId' | 'startDate' | 'endDate'>,
	): Promise<Booking> {
		return this.request<Booking>('POST', '', payload);
	}

	async update(id: number, payload: Partial<Booking>): Promise<Booking> {
		return this.request<Booking>('PUT', `/${id}`, payload);
	}

	async getUnavailableDates(
		roomId: number,
	): Promise<{ id: number; start: string; end: string }[]> {
		return this.request('GET', `/unavailable/${roomId}`);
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
