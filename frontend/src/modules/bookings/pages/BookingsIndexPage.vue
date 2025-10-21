<template>
	<BasePage title="Bookings" :loading="loading" :error="error">
		<Alert
			v-if="alert.visible"
			:type="alert.type"
			:message="alert.message"
			:visible="alert.visible"
			@close="alert.visible = false"
		/>

		<div class="d-flex justify-content-end mb-3">
			<a href="/bookings/create" class="btn btn-primary">
				<i class="bi bi-plus-circle me-1"></i> Add Booking
			</a>
		</div>

		<table class="table table-striped table-hover align-middle">
			<thead>
				<tr>
					<th>#</th>
					<th>User</th>
					<th>Room</th>
					<th>Start</th>
					<th>End</th>
					<th class="text-end">Actions</th>
				</tr>
			</thead>
			<tbody>
				<tr v-for="b in bookings" :key="b.id">
					<td>{{ b.id }}</td>
					<td>{{ b.userName }}</td>
					<td>{{ b.roomName }}</td>
					<td>{{ formatDate(b.startDate) }}</td>
					<td>{{ formatDate(b.endDate) }}</td>
					<td class="text-end">
						<a :href="`/bookings/details/${b.id}`" class="btn btn-sm btn-info me-2"
							>View</a
						>
						<a :href="`/bookings/edit/${b.id}`" class="btn btn-sm btn-warning me-2"
							>Edit</a
						>
						<button
							class="btn btn-sm btn-danger"
							@click="openDeleteModal(b.id)"
							v-if="canManageBooking(b)"
						>
							Delete
						</button>
					</td>
				</tr>

				<tr v-if="bookings.length === 0">
					<td colspan="6" class="text-center text-muted py-3">No bookings found.</td>
				</tr>
			</tbody>
		</table>

		<DeleteConfirmModal
			:visible="deleteModal.visible"
			message="Are you sure you want to delete this booking?"
			@confirm="deleteBooking"
			@cancel="closeDeleteModal"
		/>
	</BasePage>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue';
import BasePage from '../../../ui/layout/BasePage.vue';
import Alert from '../../../ui/feedback/Alert.vue';
import DeleteConfirmModal from '../../../ui/feedback/DeleteConfirmModal.vue';
import { bookingService } from '../../../services/BookingService';
import { authService } from '../../../services/AuthService';
import { getErrorMessage } from '../../../utils/errors';
import { formatDate } from '../../../utils/format';
import type { Booking, User } from '../../../types/models';

const bookings = ref<Booking[]>([]);
const currentUser = ref<User | null>(null);
const isAdmin = ref(false);
const deleteModal = ref({ visible: false, id: 0 });
const alert = ref({
	visible: false,
	type: 'info' as 'success' | 'error' | 'info' | 'warning',
	message: '',
});
const loading = ref(true);
const error = ref('');

function showAlert(type: 'success' | 'error', message: string) {
	alert.value = { visible: true, type, message };
	setTimeout(() => (alert.value.visible = false), 2500);
}

function openDeleteModal(id: number) {
	deleteModal.value = { visible: true, id };
}

function closeDeleteModal() {
	deleteModal.value = { visible: false, id: 0 };
}

function canManageBooking(booking: Booking): boolean {
	if (!currentUser.value) return false;
	return isAdmin.value || booking.userId === currentUser.value.id;
}

async function load() {
	try {
		const user = await authService.getCurrentUser();
		currentUser.value = user;
		isAdmin.value = user.role === 'Admin';

		let allBookings = await bookingService.getAll();

		if (!isAdmin.value) {
			allBookings = allBookings.filter((b) => b.userId === user.id);
		}

		bookings.value = allBookings;
	} catch (err: unknown) {
		error.value = getErrorMessage(err);
	} finally {
		loading.value = false;
	}
}

async function deleteBooking() {
	try {
		await bookingService.delete(deleteModal.value.id);
		bookings.value = bookings.value.filter((b) => b.id !== deleteModal.value.id);
		showAlert('success', 'Booking deleted.');
	} catch (err: unknown) {
		showAlert('error', getErrorMessage(err));
	} finally {
		closeDeleteModal();
	}
}

onMounted(load);
</script>
