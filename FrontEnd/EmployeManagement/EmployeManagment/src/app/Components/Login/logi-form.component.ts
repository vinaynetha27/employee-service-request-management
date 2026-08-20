import { Component, OnInit } from "@angular/core";
import { FormBuilder, FormGroup, Validators } from "@angular/forms";
import { Router } from "@angular/router";
import { AuthService } from "src/app/Services/AuthService";
import { RequestService } from "src/app/Services/requestService";

@Component({
    templateUrl: './login-form.template.html'
})

export class LoginComponent implements OnInit{
    public login!: FormGroup;
    constructor(private readonly service: AuthService,
        private readonly form: FormBuilder,
        private readonly route: Router
    ){

    }

    ngOnInit(): void {
        this.login = this.form.group({
            email: ['',
                Validators.required
            ],
            password: [
            '',
            Validators.required
            ]
        })
    }

    public onSubmit(){
        const payload = {
            ...this.login.value
        }

        this.service.login(payload).subscribe((response)=>{
            if(response){
                localStorage.setItem(
      'token',
      response.token
    );

    localStorage.setItem(
      'userId',
      response.userId.toString()
    );

    localStorage.setItem(
      'name',
      response.name
    );

    localStorage.setItem(
      'role',
      response.role
    );
                this.route.navigate(['/home']);
            }
        })
    }

}