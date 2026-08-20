import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { RequestListComponet } from './Components/Request-list/Request-list-component';
import { RequestFormComponet } from './Components/Request-form/Request-form-componet';
import { AssignRequest } from './Components/Assign-Request/Assign-request';
import { LoginComponent } from './Components/Login/logi-form.component';
import { AuthGuard } from './guards/auth.guard';

const routes: Routes = [
  {
    path: '',
    component: LoginComponent
  },
  {
    path: 'add',
    component: RequestFormComponet
  },
  {
    path: 'edit',
    component: RequestFormComponet
  },
  {
    path: 'assign',
    component: AssignRequest
  },
  {
    path: 'home',
    component: RequestListComponet,
    canActivate: [AuthGuard]
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
