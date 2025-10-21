<template>
	<BasePage title="Booking Details" :loading="loading" :error="error">
		<div v-if="booking" class="card shadow-sm p-4 mx-auto" style="max-width: 600px">
			<h4 class="fw-bold mb-4 text-center">Booking #{{ booking.id }}</h4>

			<div class="border rounded-3 p-3 bg-light mb-3">
				<p class="mb-2">
					<i class="bi bi-person-fill me-2"></i><strong>User:</strong>
					{{ booking.userName }}
				</p>
				<p class="mb-2">
					<i class="bi bi-door-open me-2"></i><strong>Room:</strong>
					{{ booking.roomName }}
				</p>
			</div>

			<!-- Calendar-style display -->
			<div class="border rounded-3 p-3 bg-white text-center">
				<h6 class="text-muted mb-3">Booking Period</h6>

				<div class="d-flex justify-content-center align-items-center gap-3">
					<div class="calendar-box bg-success-subtle border rounded-3 p-3">
						<div class="fw-bold text-success mb-1">Start</div>
						<div class="fs-5">{{ formatDate(booking.startDate) }}</div>
					</div>

					<i class="bi bi-arrow-right fs-4 text-secondary"></i>

					<div class="calendar-box bg-danger-subtle border rounded-3 p-3">
						<div class="fw-bold text-danger mb-1">End</div>
						<div class="fs-5">{{ formatDate(booking.endDate) }}</div>
					</div>
				</div>
			</div>

			<div class="text-end mt-4">
				<a
					:href="`/bookings/edit/${booking.id}`"
					v-if="canManage"
					class="btn btn-warning me-2"
				>
					<i class="bi bi-pencil"></i> Edit
				</a>
				<a href="/bookings" class="btn btn-secondary ms-2">
					<i class="bi bi-arrow-left"></i> Back
				</a>
			</div>
		</div>
	</BasePage>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue';
import BasePage from '../../../ui/layout/BasePage.vue';
import { bookingService } from '../../../services/BookingService';
import { authService } from '../../../services/AuthService';
import { formatDate } from '../../../utils/format';
import { getErrorMessage } from '../../../utils/errors';
import type { Booking, User } from '../../../types/models';

const id = Number(globalThis.window.location.pathname.split('/').at(-1));

const booking = ref<Booking | null>(null);
const currentUser = ref<User | null>(null);
const canManage = ref(false);
const error = ref('');
const loading = ref(true);

async function load() {
	try {
		currentUser.value = await authService.getCurrentUser();
		const data = await bookingService.getById(id);
		booking.value = data;
		canManage.value =
			currentUser.value.role === 'Admin' || currentUser.value.id === booking.value.userId;
	} catch (err: unknown) {
		error.value = getErrorMessage(err);
	} finally {
		loading.value = false;
	}
}

onMounted(load);
</script>

<style scoped>
.calendar-box {
	min-width: 160px;
}
</style>
