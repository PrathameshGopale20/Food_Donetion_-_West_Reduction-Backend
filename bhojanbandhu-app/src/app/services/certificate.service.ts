import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from './api';

@Injectable({
  providedIn: 'root'
})
export class CertificateService {
  constructor(private readonly api: ApiService) {}

  downloadPdf(userId: number): Observable<Blob> {
    return this.api.getBlob(`/api/certificate/generate/${userId}`);
  }
}
