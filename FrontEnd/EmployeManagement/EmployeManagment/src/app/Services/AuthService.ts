import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ILogin } from '../Models/login';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
//comments
  private readonly url =
    'https://localhost:44372/api/Request';

  constructor(
    private readonly http: HttpClient
  ) {}

  login(login: ILogin ): Observable<any> {

    return this.http.post<any>(
      `${this.url}/Login`,
      login
    );
  }

  saveLogin(response: any): void {

    localStorage.setItem(
      'token',
      response.token
    );

    localStorage.setItem(
      'role',
      response.role
    );

    localStorage.setItem(
      'userId',
      response.userId.toString()
    );

    localStorage.setItem(
      'name',
      response.name
    );
  }

  getToken(): string | null {

    return localStorage.getItem('token');

  }

  getRole(): string | null {

    return localStorage.getItem('role');

  }

  isLoggedIn(): boolean {

    return !!this.getToken();

  }

  logout(): void {

    localStorage.clear();

  }
}