import { Component, OnInit } from "@angular/core";
import { Router } from "@angular/router";
import { IServiceRequest } from "src/app/Models/Request";
import { IServiceRequestDto } from "src/app/Models/RequestDto";
import { AuthService } from "src/app/Services/AuthService";
import { RequestService } from "src/app/Services/requestService";

@Component({
    templateUrl: './Request-list-template.html'
})

export class RequestListComponet implements OnInit{
    public requestDto: IServiceRequestDto[] =[];
    public role: string | null='';
    constructor(private readonly requestService: RequestService,
         private readonly route: Router,
        private readonly authService: AuthService){
            this.role = authService.getRole();
    }

    public ngOnInit(): void {
        this.loadAllrequests();
    }

    public loadAllrequests(){
        this.requestService.getAllRequests().subscribe((response)=>{
            this.requestDto = response;
        }, (error) =>{
            console.log(error)
        })
    }

    public editForm(request: any){
        debugger
        this.route.navigate(['/edit'],{
            state:{
                request
            }
        })
    }
    
}