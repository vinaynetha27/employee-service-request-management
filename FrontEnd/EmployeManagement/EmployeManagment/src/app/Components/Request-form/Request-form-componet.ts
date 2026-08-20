import { Component, OnInit } from "@angular/core";
import { FormBuilder, FormGroup, Validators } from "@angular/forms";
import { Router } from "@angular/router";
import { IServiceRequest } from "src/app/Models/Request";
import { IServiceRequestDto } from "src/app/Models/RequestDto";
import { RequestService } from "src/app/Services/requestService";

@Component({
    templateUrl: './Request-form-template.html'
})

export class RequestFormComponet implements OnInit{
    public isEditMode: boolean = false;
    public empForm!: FormGroup;

    public serviceRequestDto: IServiceRequestDto = {
    id: 0,
    title: '',
    description: '',
    priority: '',
    status: '',
    categoryName: '',
    createdBy: '',
    createdDate: '',
    assingedTo: null ,
    categoryId: 0,
    createdById: 0,
    assingedToId: 0,
    }
    public msg: string ='';

    constructor(private readonly route: Router,
         public readonly service : RequestService,
        private readonly form: FormBuilder){
            this.createForm();
        this.init();
    }

    ngOnInit(): void {
        
    }

    public getCatUsersId(type: string, id?: number){
        if(type=== 'cat'){
        for(let i of this.service.catUsers.category){
            if(i.categoryName === this.serviceRequestDto.categoryName 
                || i.id === id
            ){
                    return i.id;
            }
        }
    }else{
        for(let i of this.service.catUsers.users){
            if(i.name === this.serviceRequestDto.createdBy || i.id === id){
                    return i.id;
            }
        }
    }
    }

    public createForm():void{
        this.empForm = this.form.group({
            title:[
                '',
                Validators.required
            ],
            description: [
        '',
        Validators.required
      ],

      categoryId: [
        '',
        Validators.required
      ],

      priority: [
        '',
        Validators.required
      ],

      status: [
        'Open',
        Validators.required
      ],

      createdById: [
        '',
        Validators.required
      ]
        });
    }

    public setValues(){
        this.empForm.setValue({
            title: this.serviceRequestDto.title,
            description: this.serviceRequestDto.description,
            categoryId: this.getCatUsersId('cat'),
            priority: this.serviceRequestDto.priority,
            status: this.serviceRequestDto.status,
            createdById: this.getCatUsersId('users')
        })
    }

    public init(){
        const item = this.route.getCurrentNavigation();
        if(item?.extras?.state?.['request']){
            this.isEditMode = true;
        this.serviceRequestDto = item?.extras?.state?.['request'];
        this.setValues();
        }
    }

  public onSubmit(): void {
    debugger
        if (this.empForm.invalid) {
            this.msg = 'Please complete all required fields.';
            return;
        }

        this.serviceRequestDto.createdDate = new Date().toISOString();

        // Construct complete data payload out of form values and base fields
        const payload: IServiceRequestDto = {
            ...this.serviceRequestDto,
            ...this.empForm.value
        };

        this.isEditMode ? this.editForm(payload) : this.addForm(payload);
    }

    public addForm(payload: IServiceRequestDto): void {
        this.service.createRequest(payload).subscribe({
            next: (response) => {
                this.msg = 'Saved Successfully';
            },
            error: (error) => {
                this.msg = 'Something went wrong';
            }
        });
    }

    public editForm(payload: IServiceRequestDto): void {
        this.service.updateRequest(payload).subscribe({
            next: (res) => {
                if (res) {
                    this.msg = "Saved Successfully";
                }
            },
            error: (err) => {
                this.msg = 'Something went wrong';
            }
        });
    }

    
}