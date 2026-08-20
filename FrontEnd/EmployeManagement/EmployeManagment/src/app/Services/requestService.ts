import { HttpClient } from "@angular/common/http";
import { EventEmitter, Injectable, OnInit } from "@angular/core";
import { IServiceRequestDto } from "../Models/RequestDto";
import { Observable } from "rxjs";
import { IServiceRequest } from "../Models/Request";
import { ILogin } from "../Models/login";


@Injectable({
    providedIn : 'root'
})

export class RequestService implements OnInit{
    public catUsers: any;
    public  url = `https://localhost:44372/api/Request`
    constructor(private readonly http: HttpClient){
        this.getCatUsers().subscribe((response)=>{
            this.catUsers = response;
            console.log(this.catUsers)
        })
    
    }

    public ngOnInit(): void {
        debugger
        this.getCatUsers().subscribe((response)=>{
            this.catUsers = response;
        })
        console.log(this.catUsers)
    }

    public getAllRequests(): Observable<IServiceRequestDto[]>{
       return this.http.get<IServiceRequestDto[]>(`${this.url}/GetAllServices`);
    }

    public createRequest(request: IServiceRequest): Observable<any>{
        return this.http.post<IServiceRequest>(`${this.url}/CreateService`, request);
    }

    public updateRequest(request: IServiceRequest): Observable<any>{
        return this.http.put<IServiceRequest>(`${this.url}/UpdateService`, request);
    }

    public deleteRequest(id: number): Observable<any>{
        return this.http.delete(`${this.url}/DeleteService/${id}`);
    }

    public assignRequest(requestId: number, assignedToId: number){
        return this.http.patch<any>(`${this.url}/AssignService/${requestId}/${assignedToId}`,{});
    }

    public getCatUsers():Observable<any>{
        return this.http.get<any>(`${this.url}/Catusers`);
    }

    public login(login: ILogin): Observable<any>{
        return this.http.post<any>(`${this.url}/Login`, login);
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