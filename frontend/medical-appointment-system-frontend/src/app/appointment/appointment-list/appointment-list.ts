import { Component, OnInit } from '@angular/core';
import { AppointmentService } from '../../../data/appointment-service';
import { PagedList } from '../../../domain/types/PagedList';
import { Appointment, VisitType } from '../../../domain/entities/Appointment';
import { Router, RouterModule } from '@angular/router';
import { Doctor } from '../../../domain/entities/Doctor';
import { DoctorService } from '../../../data/doctor-service';
import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';
import jsPDF from 'jspdf';
import autoTable from 'jspdf-autotable';
import { format } from 'date-fns';

@Component({
  selector: 'app-appointment-list',
  imports: [FormsModule, DatePipe, RouterModule],
  templateUrl: './appointment-list.html',
  styleUrl: './appointment-list.css'
})
export class AppointmentList implements OnInit {
  VisitType = VisitType;
  visitTypes = Object.values(VisitType);
  doctors: Doctor[] = [];
  appointmentPage: PagedList<Appointment> | undefined;

  searchKeyword?: string;
  filteredDoctorId?: number;
  filteredVisitType?: number;

  constructor(private appointmentService: AppointmentService, private doctorService: DoctorService, private router: Router) {
  }
  ngOnInit(): void {
    this.getDoctors();
    this.getAppointments();
  }

  getDoctors(): void {
    this.doctorService.getDoctors().subscribe(doctors => this.doctors = doctors);
  }

  getAppointments(keyword: string | undefined = undefined, pageNumber: number = 1, pageSize: number = 10, doctorId?: number, visitType?: number): void {
    this.appointmentService.getAppointmentPage(keyword, pageNumber, pageSize, doctorId, visitType).subscribe(appointmentPage => {
      this.appointmentPage = appointmentPage;
    });
  }

  navigateToAddAppointment(): void {
    this.router.navigate(['appointments/add']);
  }

  searchAppointments(keyword: string): void {
    this.searchKeyword = keyword;
    this.getAppointments(this.searchKeyword, 1, 10, this.filteredDoctorId, this.filteredVisitType);
  }

  filterAppointmentsByDoctor(event: Event) {
    const selectElement = event.target as HTMLSelectElement | null;
    if (!selectElement) return;

    this.filteredDoctorId = parseInt(selectElement.value);
    console.log('Selected Doctor:', selectElement.value);

    this.getAppointments(undefined, 1, 10, this.filteredDoctorId, this.filteredVisitType);
  }

  filterAppointmentsByVisitType(event: Event) {
    const selectElement = event.target as HTMLSelectElement | null;
    if (!selectElement) return;

    const selectedVisitType = selectElement.value as VisitType;
    this.filteredVisitType = this.visitTypes.indexOf(selectedVisitType);
    console.log('Selected Visit Type:', this.filteredVisitType);

    this.getAppointments(undefined, 1, 10, this.filteredDoctorId, this.filteredVisitType);
  }

  clearFilters(doctorSelect: HTMLSelectElement, visitTypeSelect: HTMLSelectElement) {
    doctorSelect.selectedIndex = 0;
    visitTypeSelect.selectedIndex = 0;
    this.filteredDoctorId = undefined;
    this.filteredVisitType = undefined;
    this.searchKeyword = undefined;
    this.getAppointments();
  }

  deleteAppointment(appointment: Appointment): void {
    if (!appointment && !confirm('Are you sure you want to delete this appointment?')) {
      return;
    }
    this.appointmentService.deleteAppointment(appointment.id!).subscribe(() => {
      this.getAppointments();
    });
  }


  downloadPrescriptions(appointmentId?: number): void {
    if (appointmentId) {
      this.appointmentService.getAppointmentById(appointmentId).subscribe(appointment => {
        this.generatePrescriptionReport(appointment);
      });
    }
  }



  generatePrescriptionReport(appointment: Appointment): void {
    const doc = new jsPDF();

    // Title
    doc.setFont('helvetica', 'bold');
    doc.setFontSize(18);
    doc.setTextColor(40);
    doc.text('Prescription Report', 105, 15, { align: 'center' });

    // Appointment Info
    doc.setFontSize(12);
    doc.setFont('helvetica', 'normal');
    doc.setTextColor(60);

    const infoLeft = 14;
    const lineSpacing = 8;
    let y = 30;

    doc.text(`Patient: ${appointment.patient?.name ?? 'Unknown'}`, infoLeft, y);
    y += lineSpacing;
    doc.text(`Doctor: ${appointment.doctor?.name ?? 'Unknown'}`, infoLeft, y);
    y += lineSpacing;
    doc.text(`Date: ${appointment.date ? format(new Date(appointment.date), 'dd-MMM-yyyy') : ''}`, infoLeft, y);
    y += lineSpacing;
    doc.text(`Visit Type: ${appointment.visitType ===0 ? 'First' : 'Follow Up' }`, infoLeft, y);

    // Prescriptions Table
    autoTable(doc, {
      startY: y + 12,
      head: [['Medicine', 'Dosage', 'Start Date', 'End Date']],
      body: appointment.prescriptionDetails.map((p: any) => [
        p.medicine?.name ?? 'Unknown',
        p.dosage ?? '',
        p.startDate ? format(new Date(p.startDate), 'dd-MMM-yyyy') : '',
        p.endDate ? format(new Date(p.endDate), 'dd-MMM-yyyy') : '',
      ]),
      theme: 'striped', // alternate row colors
      styles: {
        fontSize: 11,
        cellPadding: 4,
        valign: 'middle',
      },
      headStyles: {
        fillColor: [41, 128, 185], // blue header
        textColor: 255,
        fontSize: 12,
        fontStyle: 'bold',
      },
      alternateRowStyles: { fillColor: [245, 245, 245] }, // light gray rows
      margin: { left: 14, right: 14 },
    });

    // Save file
    doc.save(`prescriptions_${appointment.id}.pdf`);
  }

}
