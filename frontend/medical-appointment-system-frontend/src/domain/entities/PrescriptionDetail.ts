import { Medicine } from "./Medicine";


export interface PrescriptionDetail {
    id: number;
    medicine: Medicine;
    medicineId: number;
    quantity: number;
    dosage: string;
    startDate: Date;
    endDate: Date;
    notes: string;
    appointmentId: number
}
