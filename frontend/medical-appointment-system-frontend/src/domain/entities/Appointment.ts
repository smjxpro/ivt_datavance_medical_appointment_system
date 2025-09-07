import { Doctor } from "./Doctor";
import { Patient } from "./Patient";
import { PrescriptionDetail } from "./PrescriptionDetail";



export interface Appointment {
    id?: number;
    patientId: number;
    patient: Patient;
    doctorId: number;
    doctor: Doctor;
    date: Date;
    visitType: number;
    diagnosis: string;
    notes: string;
    prescriptionDetails: PrescriptionDetail[];
}

export enum VisitType {
    First = 'First',
    FollowUp = 'Follow Up'
}
