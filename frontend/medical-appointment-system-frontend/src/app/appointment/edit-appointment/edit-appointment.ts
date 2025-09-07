import { Component, OnInit } from '@angular/core';
import { Patient } from '../../../domain/entities/Patient';
import { Doctor } from '../../../domain/entities/Doctor';
import { Appointment } from '../../../domain/entities/Appointment';
import { AppointmentService } from '../../../data/appointment-service';
import { PatientService } from '../../../data/patient-service';
import { DoctorService } from '../../../data/doctor-service';
import { Router } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-edit-appointment',
  imports: [ReactiveFormsModule],
  templateUrl: './edit-appointment.html',
  styleUrl: './edit-appointment.css'
})
export class EditAppointment implements OnInit {

  editAppointmentForm!: FormGroup;

  patients: Patient[] = [];
  doctors: Doctor[] = [];
  visitTypes = [0, 1]
  appointment?: Appointment;

  constructor(private fb: FormBuilder, private router: Router, private appointmentService: AppointmentService, private patientService: PatientService, private doctorService: DoctorService) { }

  ngOnInit(): void {
    this.editAppointmentForm = this.fb.group({
      id: [null],
      patientId: [null, Validators.required],
      doctorId: [null, Validators.required],
      date: [null, Validators.required],
      visitType: [null, Validators.required],
      notes: [''],
      diagnosis: [''],
      prescriptionDetails: this.fb.array([])
    });
    this.getPatients();
    this.getDoctors();
    this.getAppointmentById();
  }

  getAppointmentById(): void {
    const id = this.router.url.split('/').pop();
    if (id) {
      this.appointmentService.getAppointmentById(+id).subscribe(appointment => {
        this.appointment = appointment;

        if (this.appointment) {
          // Convert to Date object
          const dateObj = new Date(this.appointment.date);

          // Format as yyyy-MM-dd
          const formattedDate = dateObj.toISOString().split('T')[0];
          this.editAppointmentForm.patchValue({
            id: this.appointment.id,
            patientId: this.appointment.patientId,
            doctorId: this.appointment.doctorId,
            date: formattedDate,
            visitType: this.appointment.visitType,
            notes: this.appointment.notes,
            diagnosis: this.appointment.diagnosis,
            prescriptionDetails: this.appointment.prescriptionDetails
          });
        } else {
          this.router.navigate(['/not-found']);
        }
      });
    }
  }

  getPatients(): void {
    this.patientService.getPatients().subscribe(patients => {
      this.patients = patients;
    });
  }

  getDoctors(): void {
    this.doctorService.getDoctors().subscribe(doctors => {
      this.doctors = doctors;
    });
  }

  editAppointment() {
    if (this.editAppointmentForm.valid) {
      console.log(this.editAppointmentForm.value);
      this.appointmentService.editAppointment(this.editAppointmentForm.value).subscribe(() => {
        this.router.navigate(['/appointments']);
      });
    }
  }

  cancelEditAppointment() {
    // reset or navigate back
  }
}


