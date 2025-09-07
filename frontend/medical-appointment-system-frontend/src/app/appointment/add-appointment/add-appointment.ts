import { Component, OnInit } from '@angular/core';
import { AppointmentService } from '../../../data/appointment-service';
import { Router } from '@angular/router';
import { Patient } from '../../../domain/entities/Patient';
import { Doctor } from '../../../domain/entities/Doctor';
import { PatientService } from '../../../data/patient-service';
import { DoctorService } from '../../../data/doctor-service';
import { Appointment } from '../../../domain/entities/Appointment';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-add-appointment',
  imports: [ReactiveFormsModule],
  templateUrl: './add-appointment.html',
  styleUrl: './add-appointment.css'
})
export class AddAppointment implements OnInit {
  
  addAppointmentForm!: FormGroup;

  patients: Patient[] = [];
  doctors: Doctor[] = [];
  visitTypes = [0, 1]
  appointment?: Appointment;

  constructor(private fb: FormBuilder, private router: Router, private appointmentService: AppointmentService, private patientService: PatientService, private doctorService: DoctorService) { }

  ngOnInit(): void {
    this.addAppointmentForm = this.fb.group({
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

  addAppointment() {
    if (this.addAppointmentForm.valid) {
      console.log(this.addAppointmentForm.value);
      this.appointmentService.addAppointment(this.addAppointmentForm.value).subscribe(() => {
        this.router.navigate(['/appointments']);
      });
    }
  }

  cancelAddAppointment() {
    this.router.navigate(['/appointments']);
  }
}
