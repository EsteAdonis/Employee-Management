import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Deparment } from './deparment';

describe('Deparment', () => {
  let component: Deparment;
  let fixture: ComponentFixture<Deparment>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Deparment],
    }).compileComponents();

    fixture = TestBed.createComponent(Deparment);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
