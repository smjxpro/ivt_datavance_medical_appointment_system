import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Medicine } from '../domain/entities/Medicine';
import { environment } from '../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class MedicineService {
  constructor(private http: HttpClient) { }

  getMedicines(): Observable<Medicine[]> {
    return this.http.get<Medicine[]>(environment.apiUrl + '/medicines');
  }
}
