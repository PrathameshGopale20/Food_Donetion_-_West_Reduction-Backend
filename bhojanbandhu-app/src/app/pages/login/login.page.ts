import { Component } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastController } from '@ionic/angular';
import { AuthService } from '../../services/auth';
import { UserRole } from '../../models/auth.models';
import { firstValueFrom } from 'rxjs';
import { TranslateService } from '@ngx-translate/core';
import { LanguageService } from '../../services/language';

@Component({
  selector: 'app-login',
  templateUrl: './login.page.html',
  styleUrls: ['./login.page.scss'],
  standalone: false
})
export class LoginPage {
  readonly loginForm = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]]
  });

  readonly registerForm = this.fb.group({
    fullName: ['', [Validators.required]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]],
    role: ['Donor' as UserRole, [Validators.required]]
  });

  mode: 'login' | 'register' = 'login';

  constructor(
    private readonly fb: FormBuilder,
    private readonly auth: AuthService,
    private readonly router: Router,
    private readonly toast: ToastController,
    private readonly language: LanguageService,
    private readonly translate: TranslateService
  ) {}

  toggleLanguage() {
    this.language.toggle();
  }

  languageLabel() {
    return this.language.current === 'mr' ? 'EN' : 'MR';
  }

  setMode(mode: 'login' | 'register') {
    this.mode = mode;
  }

  async forgotPassword() {
    await this.presentToast(this.translate.instant('AUTH.SPLIT_FORGOT_SOON'), 'medium');
  }

  async submitLogin() {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    try {
      const raw = this.loginForm.getRawValue();
      const res = await firstValueFrom(this.auth.login({ email: raw.email ?? '', password: raw.password ?? '' }));
      await this.presentToast(this.translate.instant('AUTH.LOGIN_SUCCESS'), 'success');
      this.navigateByRole(res?.role);
    } catch (e: any) {
      await this.presentToast(e?.message ?? this.translate.instant('AUTH.LOGIN_FAILED'), 'danger');
    }
  }

  async submitRegister() {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    try {
      const raw = this.registerForm.getRawValue();
      const res = await firstValueFrom(
        this.auth.register({
          fullName: raw.fullName ?? '',
          email: raw.email ?? '',
          password: raw.password ?? '',
          role: (raw.role ?? 'Donor') as UserRole
        })
      );
      await this.presentToast(this.translate.instant('AUTH.REGISTER_SUCCESS'), 'success');
      this.navigateByRole(res?.role);
    } catch (e: any) {
      await this.presentToast(e?.message ?? this.translate.instant('AUTH.REGISTER_FAILED'), 'danger');
    }
  }

  private navigateByRole(role?: string) {
    switch (role) {
      case 'Donor':
        return this.router.navigateByUrl('/donor');
      case 'NGO':
        return this.router.navigateByUrl('/ngo');
      case 'Volunteer':
        return this.router.navigateByUrl('/volunteer');
      case 'Admin':
        return this.router.navigateByUrl('/admin-dashboard');
      default:
        return this.router.navigateByUrl('/dashboard');
    }
  }

  private async presentToast(message: string, color: string) {
    const t = await this.toast.create({ message, duration: 2000, color, position: 'top' });
    await t.present();
  }
}
