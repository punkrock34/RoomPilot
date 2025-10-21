<template>
	<BasePage title="Edit Booking" :loading="loading" :error="error">
		<form
			v-if="bookingLoaded"
			class="card shadow-sm p-4 mx-auto"
			style="max-width: 500px"
			@submit.prevent="save"
		>
			<div v-if="isAdmin" class="mb-3">
				<label class="form-label fw-bold">User</label>
				<select v-model="userId" class="form-select" required>
					<option v-for="u in users" :key="u.id" :value="u.id">{{ u.name }}</option>
				</select>
			</div>

			<div class="mb-3">
				<label class="form-label fw-bold">Room</label>
				<select
					v-model="roomId"
					class="form-select"
					@change="loadUnavailableDates"
					required
				>
					<option value="">Select Room</option>
					<option v-for="r in rooms" :key="r.id" :value="r.id">{{ r.name }}</option>
				</select>
			</div>

			<div class="mb-3">
				<label class="form-label fw-bold">Booking Dates</label>
				<VueDatePicker
					v-model="dateRange"
					range
					:enable-time-picker="false"
					format="yyyy-MM-dd"
					:disabled-dates="isDateDisabled"
					placeholder="Select start and end date"
					class="w-100"
				/>
				<div v-if="bookedRanges.length" class="form-text text-muted mt-1">
					Booked ranges are disabled for this room.
				</div>
			</div>

			<div class="text-end">
				<button class="btn btn-success" type="submit">Save Changes</button>
				<a href="/bookings" class="btn btn-secondary ms-2">Cancel</a>
			</div>
		</form>
	</BasePage>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue';
import VueDatePicker from '@vuepic/vue-datepicker';
import '@vuepic/vue-datepicker/dist/main.css';
import BasePage from '../../../ui/layout/BasePage.vue';
import { bookingService } from '../../../services/BookingService';
import { userService } from '../../../services/UserService';
import { roomService } from '../../../services/RoomService';
import { authService } from '../../../services/AuthService';
import { getErrorMessage } from '../../../utils/errors';
import type { User, Room } from '../../../types/models';

const id = Number(globalThis.window.location.pathname.split('/').at(-1));

const userId = ref<number | null>(null);
const roomId = ref<number | null>(null);
const dateRange = ref<[Date, Date] | null>(null);
const users = ref<User[]>([]);
const rooms = ref<Room[]>([]);
const bookedRanges = ref<{ id: number; start: Date; end: Date }[]>([]);
const isAdmin = ref(false);
const error = ref('');
const loading = ref(true);
const bookingLoaded = ref(false);

function isDateDisabled(date: Date): boolean {
	return bookedRanges.value.some(({ start, end }) => date >= start && date <= end);
}

async function loadUnavailableDates() {
	if (!roomId.value) return;
	try {
		const unavailable = await bookingService.getUnavailableDates(roomId.value);
		bookedRanges.value = unavailable.map((r) => ({
			id: r.id,
			start: new Date(r.start),
			end: new Date(r.end),
		}));
	} catch {
		bookedRanges.value = [];
	}
}

async function save() {
	if (!dateRange.value || !roomId.value) {
		error.value = 'Please select all fields.';
		return;
	}
	try {
		await bookingService.update(id, {
			id,
			userId: userId.value!,
			roomId: roomId.value,
			startDate: dateRange.value[0].toISOString(),
			endDate: dateRange.value[1].toISOString(),
		});
		globalThis.window.location.href = '/bookings';
	} catch (err: unknown) {
		error.value = getErrorMessage(err);
	}
}

onMounted(async () => {
	try {
		const currentUser = await authService.getCurrentUser();
		isAdmin.value = currentUser.role === 'Admin';

		if (isAdmin.value) {
			users.value = await userService.getAll();
		} else {
			userId.value = currentUser.id;
		}

		rooms.value = await roomService.getAll();

		const booking = await bookingService.getById(id);
		userId.value = booking.userId;
		roomId.value = booking.roomId;
		dateRange.value = [new Date(booking.startDate), new Date(booking.endDate)];

		await loadUnavailableDates();
		bookingLoaded.value = true;
	} catch (err: unknown) {
		error.value = getErrorMessage(err);
	} finally {
		loading.value = false;
	}
});
</script>
