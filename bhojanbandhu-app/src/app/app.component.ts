import { Component, OnInit } from '@angular/core';
import { LanguageService } from './services/language';

@Component({
  selector: 'app-root',
  templateUrl: 'app.component.html',
  styleUrls: ['app.component.scss'],
  standalone: false,
})
export class AppComponent implements OnInit {
  constructor(private readonly language: LanguageService) {}

  ngOnInit(): void {
    this.language.init();
  }
}
