import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { PagedList } from '../domain/types/PagedList';
import { Appointment } from '../domain/entities/Appointment';
import { Observable } from 'rxjs';
import { environment } from '../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AppointmentService {
  constructor(private http: HttpClient) {

  }
  deleteAppointment(id: number): Observable<void> {
    return this.http.delete<void>(environment.apiUrl + '/appointments/' + id);
  }
  editAppointment(appoinment: Appointment) {
    console.log("appinment", appoinment);

    return this.http.put(environment.apiUrl + '/appointments/' + appoinment.id, appoinment);
  }
  getAppointmentById(id: number): Observable<Appointment> {
    return this.http.get<Appointment>(environment.apiUrl + '/appointments/' + id);
  }

  getAppointmentPage(keyword: string | undefined = undefined, pageNumber: number = 1, pageSize: number = 10, doctorId?: number, visitType?: number): Observable<PagedList<Appointment>> {
    let url = environment.apiUrl + '/appointments?' + 'pageNumber=' + pageNumber + '&pageSize=' + pageSize;
    if (keyword) {
      url = url + '&keyword=' + keyword;
    }
    if (doctorId) {
      url = url + '&doctorId=' + doctorId;
    }
    if (visitType !== undefined) {
      url = url + '&visitType=' + visitType;
    }

    console.log(url);
    return this.http.get<PagedList<Appointment>>(url);

  }

  addAppointment(appointment: Appointment): Observable<Appointment> {
    return this.http.post<Appointment>(environment.apiUrl + '/appointments', appointment);
  }

}
