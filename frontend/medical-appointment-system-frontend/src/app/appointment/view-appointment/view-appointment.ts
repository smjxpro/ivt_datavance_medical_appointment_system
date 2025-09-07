import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, FormArray, Validators, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { CommonModule, DatePipe } from '@angular/common';
import { Router } from '@angular/router';
import { AppointmentService } from '../../../data/appointment-service';
import { MedicineService } from '../../../data/medicine-service';
import { Medicine } from '../../../domain/entities/Medicine';
import { Appointment } from '../../../domain/entities/Appointment';
import { PrescriptionDetail } from '../../../domain/entities/PrescriptionDetail';

@Component({
  selector: 'app-view-appointment',
  templateUrl: './view-appointment.html',
  styleUrls: ['./view-appointment.css'],
  imports: [CommonModule, ReactiveFormsModule, FormsModule, DatePipe],
})
export class ViewAppointment implements OnInit {

  constructor(private fb: FormBuilder, private router: Router, private appointmentService: AppointmentService, private medicineService: MedicineService) { }
  ngOnInit(): void {
    this.medicineService.getMedicines().subscribe(medicines => this.medicines = medicines);
    this.getAppointmentById();
  }
  getAppointmentById() {
    const id = this.router.url.split('/').pop();
    if (id) {
      this.appointmentService.getAppointmentById(+id).subscribe(appointment => this.appointment = appointment);
    }
  }
  editing: { row: number; field: string } | null = null;

  medicines : Medicine[] = [];

  appointment!: Appointment;

  newPrescriptions: any[] = [];

  startEdit(row: number, field: string) {
    this.editing = { row, field };
  }

  stopEdit() {
    this.editing = null;
  }

  isEditing(row: number, field: string) {
    return this.editing?.row === row && (this.editing?.field === field || this.editing?.field === 'all');
  }

  getMedicineName(id: number) {
    return this.medicines.find(m => m.id === id)?.name || 'Unknown';
  }

  addPrescription() {
    this.newPrescriptions.push({
      medicineId: this.medicines[0].id,
      dosage: '',
      startDate: new Date().toISOString().split('T')[0],
      endDate: new Date().toISOString().split('T')[0],
      notes: ''
    });
  }

  deletePrescription(index: number, isNew: boolean = false) {
    if (isNew) {
      this.newPrescriptions.splice(index, 1);
    } else {
      this.appointment.prescriptionDetails.splice(index, 1);
    }
  }

  save() {
    // this.appointment.prescriptionDetails = this.appointment.prescriptionDetails.concat(this.newPrescriptions);

    const pds : PrescriptionDetail[] = [];

    this.newPrescriptions.forEach(np => {
      np.appointmentId = this.appointment.id;
      np.startDate = new Date(np.startDate);
      np.endDate = new Date(np.endDate);
      pds.push(np);
    });
    this.appointment.prescriptionDetails = this.appointment.prescriptionDetails.concat(pds);
    this.appointmentService.editAppointment(this.appointment).subscribe(() => {
      this.router.navigate(['/appointments']);
    });
  }
}
