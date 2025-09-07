import { Routes } from '@angular/router';
import { AppointmentList } from './appointment/appointment-list/appointment-list';
import { AddAppointment } from './appointment/add-appointment/add-appointment';
import { ViewAppointment } from './appointment/view-appointment/view-appointment';
import { EditAppointment } from './appointment/edit-appointment/edit-appointment';

export const routes: Routes = [
    { path: '', redirectTo: 'appointments', pathMatch: 'full' },
    { path: 'appointments', component: AppointmentList },
    { path: 'appointments/add', component: AddAppointment },
    { path: 'appointments/view/:id', component: ViewAppointment },
    { path: 'appointments/edit/:id', component: EditAppointment },
    { path: '**', redirectTo: 'appointments' }
];
