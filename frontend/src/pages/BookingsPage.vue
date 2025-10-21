<template>
	<BasePage title="Bookings" :loading="loading" :error="error">
		<Alert
			v-if="alert.visible"
			:type="alert.type"
			:message="alert.message"
			:visible="alert.visible"
			@close="alert.visible = false"
		/>

		<div class="card shadow-sm mb-4">
			<div class="card-body">
				<div class="row g-3 align-items-end">
					<div class="col-md-3">
						<label class="form-label fw-bold">User</label>
						<select v-model.number="userId" class="form-select">
							<option :value="0" disabled>Select user</option>
							<option v-for="u in users" :key="u.id" :value="u.id">
								{{ u.name }} ({{ u.email }})
							</option>
						</select>
					</div>

					<div class="col-md-3">
						<label class="form-label fw-bold">Room</label>
						<select v-model.number="roomId" class="form-select">
							<option :value="0" disabled>Select room</option>
							<option v-for="r in rooms" :key="r.id" :value="r.id">
								{{ r.name }} — {{ r.capacity }}p
							</option>
						</select>
					</div>

					<div class="col-md-3">
						<label class="form-label fw-bold">Start</label>
						<Datepicker
							v-model="startDate"
							:enable-time-picker="true"
							:is-24="true"
							format="yyyy-MM-dd HH:mm"
							:minutes-increment="5"
							placeholder="Select start date"
						/>
					</div>

					<div class="col-md-3">
						<label class="form-label fw-bold">End</label>
						<Datepicker
							v-model="endDate"
							:enable-time-picker="true"
							:is-24="true"
							format="yyyy-MM-dd HH:mm"
							:minutes-increment="5"
							placeholder="Select end date"
						/>
					</div>

					<div class="col-12 text-end">
						<button class="btn btn-outline-secondary me-2" @click="checkAvailability">
							Check availability
						</button>
						<button class="btn btn-primary" @click="createBooking">Book room</button>
					</div>
				</div>
			</div>
		</div>

		<table class="table table-striped table-hover align-middle">
			<thead>
				<tr>
					<th>#</th>
					<th>User</th>
					<th>Room</th>
					<th>From</th>
					<th>To</th>
					<th></th>
				</tr>
			</thead>
			<tbody>
				<tr v-for="b in bookings" :key="b.id">
					<td>{{ b.id }}</td>
					<td>{{ userName(b.userId) }}</td>
					<td>{{ roomName(b.roomId) }}</td>
					<td>{{ fmt(b.startDate) }}</td>
					<td>{{ fmt(b.endDate) }}</td>
					<td class="text-end">
						<button class="btn btn-danger btn-sm" @click="deleteBooking(b.id)">
							Delete
						</button>
					</td>
				</tr>
				<tr v-if="bookings.length === 0">
					<td colspan="6" class="text-center text-muted py-3">No bookings</td>
				</tr>
			</tbody>
		</table>
	</BasePage>
</template>

<script setup lang="ts">
import { ref, onMounted, watchEffect } from 'vue';
import BasePage from '../components/layout/BasePage.vue';
import Alert from '../components/ui/Alert.vue';
import Datepicker from '@vuepic/vue-datepicker';
import '@vuepic/vue-datepicker/dist/main.css';
import { handleApiResponse } from '../logic/http';
import { usePageLoader } from '../logic/usePageLoader';
import type { Booking } from '../models/Booking';
import type { User } from '../models/User';
import type { Room } from '../models/Room';
import { getErrorMessage } from '../logic/errors';

const apiUrl = '/api/bookings';
const apiUsersUrl = '/api/users';
const apiRoomsUrl = '/api/rooms';

const users = ref<User[]>([]);
const rooms = ref<Room[]>([]);
const bookings = ref<Booking[]>([]);
const userId = ref<number>(0);
const roomId = ref<number>(0);
const startDate = ref<Date | null>(null);
const endDate = ref<Date | null>(null);

const alert = ref({
	visible: false,
	type: 'info' as 'success' | 'error' | 'info' | 'warning',
	message: '',
});
function showAlert(type: 'success' | 'error' | 'info' | 'warning', message: string) {
	alert.value = { visible: true, type, message };
	setTimeout(() => (alert.value.visible = false), 3000);
}

async function fetchBookings(): Promise<Booking[]> {
	const res = await fetch(apiUrl);
	return handleApiResponse(res);
}
const { loading, data, error, load } = usePageLoader(fetchBookings);

function fmt(iso: string) {
	return new Date(iso).toLocaleString();
}
function userName(id: number) {
	return users.value.find((x) => x.id === id)?.name ?? `#${id}`;
}
function roomName(id: number) {
	return rooms.value.find((x) => x.id === id)?.name ?? `#${id}`;
}

async function reloadAll() {
	users.value = await handleApiResponse(await fetch(apiUsersUrl));
	rooms.value = await handleApiResponse(await fetch(apiRoomsUrl));
	await load();
}

async function checkAvailability() {
	if (!roomId.value || !startDate.value || !endDate.value)
		return showAlert('warning', 'Select room, start and end.');
	const qs = new URLSearchParams({
		roomId: String(roomId.value),
		start: startDate.value.toISOString(),
		end: endDate.value.toISOString(),
	});
	try {
		const res = await fetch(`${apiUrl}/availability?${qs.toString()}`);
		const result = await handleApiResponse(res);
		if (result.available) showAlert('success', 'Room is available');
		else showAlert('error', 'Room is NOT available');
	} catch (err: unknown) {
		showAlert('error', getErrorMessage(err));
	}
}

async function createBooking() {
	if (!userId.value || !roomId.value || !startDate.value || !endDate.value)
		return showAlert('warning', 'Please fill all fields.');
	try {
		await handleApiResponse(
			await fetch(apiUrl, {
				method: 'POST',
				headers: { 'Content-Type': 'application/json' },
				body: JSON.stringify({
					userId: userId.value,
					roomId: roomId.value,
					startDate: startDate.value.toISOString(),
					endDate: endDate.value.toISOString(),
				}),
			}),
		);
		showAlert('success', 'Booking created');
		await reloadAll();
		clearForm();
	} catch (err: unknown) {
		showAlert('error', getErrorMessage(err));
	}
}

async function deleteBooking(id: number) {
	if (!confirm('Delete this booking?')) return;
	try {
		await handleApiResponse(await fetch(`${apiUrl}/${id}`, { method: 'DELETE' }));
		await reloadAll();
		showAlert('success', 'Booking deleted');
	} catch (err: unknown) {
		showAlert('error', getErrorMessage(err));
	}
}

function clearForm() {
	userId.value = 0;
	roomId.value = 0;
	startDate.value = null;
	endDate.value = null;
}

onMounted(reloadAll);
watchEffect(() => {
	if (data.value) bookings.value = data.value;
});
</script>
