import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Deparment } from './deparment';

describe('Deparment', () => {
  let fixture: ComponentFixture<Deparment>;
  let http: HttpTestingController;
  let page: HTMLElement;
  const url = 'http://localhost:5226/api/Deparment';
  const listUrl = `${url}?page=1&pageSize=10`;
  const department = { departmentId: 7, departName: 'Engineering', isActive: true };

  function load(records = [department]): void {
    http.expectOne({ method: 'GET', url: listUrl }).flush({ page: 1, pageSize: 10, totalCount: records.length, totalPages: records.length ? 1 : 0, items: records });
    fixture.detectChanges();
  }

  function click(text: string): void {
    const button = Array.from(page.querySelectorAll('button')).find(item => item.textContent?.trim() === text);
    expect(button, `Missing button: ${text}`).toBeTruthy();
    button!.click();
    fixture.detectChanges();
  }

  function enterName(value: string): void {
    const input = page.querySelector<HTMLInputElement>('#department-name')!;
    input.value = value;
    input.dispatchEvent(new Event('input'));
    input.dispatchEvent(new Event('blur'));
    fixture.detectChanges();
  }

  function selectInactive(): void {
    const select = page.querySelector<HTMLSelectElement>('select')!;
    select.selectedIndex = 1;
    select.dispatchEvent(new Event('change'));
    fixture.detectChanges();
  }

  function submit(): void {
    page.querySelector('form')!.dispatchEvent(new Event('submit', { bubbles: true, cancelable: true }));
    fixture.detectChanges();
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Deparment],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(Deparment);
    http = TestBed.inject(HttpTestingController);
    page = fixture.nativeElement;
    fixture.detectChanges();
  });

  afterEach(() => http.verify());

  it('loads departments on entry and displays the requested headers and status text', () => {
    load([department, { departmentId: 8, departName: 'Finance', isActive: false }]);
    expect(Array.from(page.querySelectorAll('th')).map(item => item.textContent)).toEqual(['Id', 'Department Name', 'Active', 'Action']);
    expect(Array.from(page.querySelectorAll('.status-badge')).map(item => item.textContent?.trim())).toEqual(['Active', 'Inactive']);
  });

  it('creates an inactive department, prevents duplicate submits, and reloads the grid', () => {
    load([]);
    enterName('  Finance  ');
    selectInactive();
    click('Acept');
    const request = http.expectOne({ method: 'POST', url });
    expect(request.request.body).toEqual({ departName: 'Finance', isActive: false });
    submit();
    http.expectNone({ method: 'POST', url });
    request.flush({ departmentId: 8, departName: 'Finance', isActive: false });
    load([{ departmentId: 8, departName: 'Finance', isActive: false }]);
    expect(page.querySelector('tbody')!.textContent).toContain('Finance');
    expect(page.textContent).toContain('Department created successfully.');
    expect(page.querySelector<HTMLInputElement>('#department-name')!.value).toBe('');
  });

  it('loads the selected record into the form and sends an update with its ID', () => {
    load();
    click('Update');
    http.expectOne({ method: 'GET', url: `${url}/7` }).flush(department);
    fixture.detectChanges();
    expect(page.querySelector<HTMLInputElement>('#department-name')!.value).toBe('Engineering');
    expect(page.querySelector('#form-title')!.textContent).toBe('Edit department');
    enterName('Platform');
    selectInactive();
    click('Acept');
    const request = http.expectOne({ method: 'PUT', url: `${url}/7` });
    expect(request.request.body).toEqual({ departmentId: 7, departName: 'Platform', isActive: false });
    request.flush(null, { status: 204, statusText: 'No Content' });
    load([{ ...department, departName: 'Platform', isActive: false }]);
    expect(page.querySelector('tbody')!.textContent).toContain('Platform');
    expect(page.querySelector('#form-title')!.textContent).toBe('New department');
  });

  it('cancels edit without changing the department', () => {
    load();
    click('Update');
    http.expectOne(`${url}/7`).flush(department);
    fixture.detectChanges();
    enterName('Changed');
    click('Cancel edit');
    expect(page.querySelector<HTMLInputElement>('#department-name')!.value).toBe('');
    expect(page.querySelector('tbody')!.textContent).toContain('Engineering');
  });

  it('requires confirmation before deleting and reloads the grid after deletion', () => {
    load();
    click('Delete');
    http.expectNone({ method: 'DELETE', url: `${url}/7` });
    click('Cancel');
    http.expectNone({ method: 'DELETE', url: `${url}/7` });
    click('Delete');
    click('Confirm delete');
    http.expectOne({ method: 'DELETE', url: `${url}/7` }).flush(null, { status: 204, statusText: 'No Content' });
    load([]);
    expect(page.textContent).toContain('Department deleted successfully.');
    expect(page.textContent).toContain('No departments yet');
  });

  it('rejects blank, whitespace-only and overlong names', () => {
    load([]);
    for (const name of ['', '   ', 'x'.repeat(51)]) {
      enterName(name);
      submit();
      http.expectNone({ method: 'POST', url });
      expect(page.querySelector<HTMLButtonElement>('[type="submit"]')!.disabled).toBe(true);
      expect(page.querySelector('#name-error')!.textContent?.trim()).not.toBe('');
    }
  });

  it('keeps entered values and shows duplicate-name errors when save fails', () => {
    load();
    enterName('Engineering');
    click('Acept');
    http.expectOne({ method: 'POST', url }).flush("A department named 'Engineering' already exists.", { status: 409, statusText: 'Conflict' });
    fixture.detectChanges();
    expect(page.querySelector('[role="alert"]')!.textContent).toContain('already exists');
    expect(page.querySelector<HTMLInputElement>('#department-name')!.value).toBe('Engineering');
    expect(page.querySelector<HTMLButtonElement>('[type="submit"]')!.disabled).toBe(false);
  });

  it('keeps a referenced department in the grid when deletion is rejected', () => {
    load();
    click('Delete');
    click('Confirm delete');
    http.expectOne({ method: 'DELETE', url: `${url}/7` }).flush('This department cannot be deleted because it is referenced by a designation.', { status: 409, statusText: 'Conflict' });
    fixture.detectChanges();
    expect(page.querySelector('[role="alert"]')!.textContent).toContain('referenced by a designation');
    expect(page.querySelector('tbody')!.textContent).toContain('Engineering');
  });

  it('allows retry after a network failure and distinguishes failure from an empty list', () => {
    http.expectOne(listUrl).error(new ProgressEvent('error'));
    fixture.detectChanges();
    expect(page.textContent).toContain('Cannot reach the Web API');
    expect(page.textContent).not.toContain('No departments yet');
    click('Refresh');
    load();
    expect(page.querySelector('[role="alert"]')).toBeNull();
    expect(page.textContent).toContain('Engineering');
  });

  it('reports a failed refresh separately from a successful save', () => {
    load();
    enterName('Finance');
    click('Acept');
    http.expectOne({ method: 'POST', url }).flush({ departmentId: 8, departName: 'Finance', isActive: true });
    http.expectOne({ method: 'GET', url: listUrl }).flush({}, { status: 500, statusText: 'Server Error' });
    fixture.detectChanges();
    expect(page.textContent).toContain('Department created successfully.');
    expect(page.textContent).toContain('Any displayed records may be out of date.');
    expect(page.querySelector('tbody')!.textContent).toContain('Engineering');
  });
});
