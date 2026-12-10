import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-login',
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {
  protected loginModel = {
    Email: '',
    ContactNumber: '',
  };

  protected onContactNumberChange(value: string): void {
    this.loginModel.ContactNumber = value.replace(/\D/g, '').slice(0, 10);
  }
}
