
export interface PagedList<T> {
    page: number;
    size: number;
    totalItems: number;
    totalPages: number;
    items: T[];
}


