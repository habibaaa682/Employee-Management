import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CustomProperty } from '../models/employee.models';

@Injectable({
  providedIn: 'root',
})
export class PropertyService {
  private apiUrl = '/api/property';

  constructor(private http: HttpClient) {}

  getProperties(): Observable<CustomProperty[]> {
    return this.http.get<CustomProperty[]>(this.apiUrl);
  }

  getPropertyById(id: number): Observable<CustomProperty> {
    return this.http.get<CustomProperty>(`${this.apiUrl}/${id}`);
  }

  addProperty(property: CustomProperty): Observable<CustomProperty> {
    return this.http.post<CustomProperty>(this.apiUrl, property);
  }

  updateProperty(
    id: number,
    property: CustomProperty
  ): Observable<CustomProperty> {
    return this.http.put<CustomProperty>(`${this.apiUrl}/${id}`, property);
  }

  deleteProperty(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
