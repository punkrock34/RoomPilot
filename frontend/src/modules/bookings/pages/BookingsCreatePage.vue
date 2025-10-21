<template>
	<BasePage title="Create Booking" :loading="false" :error="error">
		<form class="card shadow-sm p-4 mx-auto" style="max-width: 500px" @submit.prevent="create">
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
			</div>

			<div class="text-end">
				<button class="btn btn-success" type="submit">Create</button>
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

const userId = ref<number | null>(null);
const roomId = ref<number | null>(null);
const dateRange = ref<[Date, Date] | null>(null);
const users = ref<User[]>([]);
const rooms = ref<Room[]>([]);
const bookedRanges = ref<{ start: Date; end: Date }[]>([]);
const isAdmin = ref(false);
const error = ref('');

function isDateDisabled(date: Date): boolean {
	console.log(
		'is date disabled: ',
		bookedRanges.value.some(({ start, end }) => date >= start && date <= end),
		date,
	);
	return bookedRanges.value.some(({ start, end }) => date >= start && date <= end);
}

async function loadUnavailableDates() {
	if (!roomId.value) return;

	try {
		const unavailable = await bookingService.getUnavailableDates(roomId.value);
		bookedRanges.value = unavailable.map((r) => ({
			start: new Date(r.start),
			end: new Date(r.end),
		}));
	} catch {
		bookedRanges.value = [];
	}
}

async function create() {
	if (!dateRange.value || dateRange.value.length !== 2) {
		error.value = 'Please select a valid start and end date.';
		return;
	}

	try {
		await bookingService.create({
			userId: userId.value!,
			roomId: roomId.value!,
			startDate: dateRange.value[0].toISOString(),
			endDate: dateRange.value[1].toISOString(),
		});
		globalThis.window.location.href = '/bookings';
	} catch (err: unknown) {
		error.value = getErrorMessage(err);
	}
}

onMounted(async () => {
	const currentUser = await authService.getCurrentUser();
	isAdmin.value = currentUser.role === 'Admin';

	if (isAdmin.value) {
		users.value = await userService.getAll();
	} else {
		userId.value = currentUser.id;
	}

	rooms.value = await roomService.getAll();
});
</script>
