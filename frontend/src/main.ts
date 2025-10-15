import { createApp, type Component } from 'vue';
import UsersPage from './pages/UsersPage.vue';
import RoomsPage from './pages/RoomsPage.vue';
import BookingsPage from './pages/BookingsPage.vue';

const controller = document.body.getAttribute('data-controller');

const vuePages: Record<string, Component> = {
	Users: UsersPage,
	Rooms: RoomsPage,
	Bookings: BookingsPage,
};

const PageComponent = vuePages[controller ?? ''];
if (PageComponent) {
	createApp(PageComponent).mount('#vue-root');
}
