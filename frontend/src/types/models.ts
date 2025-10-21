export interface User {
	id: number;
	name: string;
	email: string;
	password?: string;
	role: 'User' | 'Admin';
}

export interface Room {
	id: number;
	name: string;
	capacity: number;
}

export interface Booking {
	id: number;
	userId: number;
	userName: string;
	roomId: number;
	roomName: string;
	startDate: string;
	endDate: string;
}
