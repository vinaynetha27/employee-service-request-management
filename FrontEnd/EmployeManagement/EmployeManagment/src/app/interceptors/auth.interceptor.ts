import { Injectable } from '@angular/core';
import {
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpInterceptor
} from '@angular/common/http';
import { Observable } from 'rxjs';
import { RequestService } from '../Services/requestService';
import { AuthService } from '../Services/AuthService';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {

  constructor(private readonly service: AuthService) {}

  intercept(
  request: HttpRequest<any>,
  next: HttpHandler
): Observable<HttpEvent<any>> {

  // Don't attach token to login
  if (request.url.includes('/Auth/login')) {
    return next.handle(request);
  }

  const token = this.service.getToken();

  if (!token) {
    return next.handle(request);
  }

  const authRequest = request.clone({
    setHeaders: {
      Authorization: `Bearer ${token}`
    }
  });

  return next.handle(authRequest);
}
}
