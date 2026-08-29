const DATE_PART_PATTERN = /^(\d{4})-(\d{2})-(\d{2})/;
const TIME_PART_PATTERN = /(?:T|\s)?(\d{2}):(\d{2})/;
const TIMEZONE_PATTERN = /(Z|[+-]\d{2}:\d{2})$/i;

export function FormatTime(timeString?: string | null): string {
  if (!timeString) return "--:--";

  const timeMatch = timeString.match(TIME_PART_PATTERN);

  if (!timeMatch) return "--:--";

  return `${timeMatch[1]}:${timeMatch[2]}`;
}

export function FormatDate(dateString?: string | null): string {
  if (!dateString) return "--/--/----";

  const dateMatch = dateString.match(DATE_PART_PATTERN);

  if (!dateMatch) return "--/--/----";

  const [, year, month, day] = dateMatch;
  return `${day}/${month}/${year}`;
}

export function CriarDataLocal(data?: string | null) {
  if (!data) return new Date(Number.NaN);

  const dateMatch = data.match(DATE_PART_PATTERN);
  if (!dateMatch) return new Date(Number.NaN);

  const [, ano, mes, dia] = dateMatch.map(Number);
  return new Date(ano, mes - 1, dia, 12, 0, 0);
}

export function FormatarDataEntrada(data: Date) {
  const ano = data.getFullYear();
  const mes = String(data.getMonth() + 1).padStart(2, "0");
  const dia = String(data.getDate()).padStart(2, "0");

  return `${ano}-${mes}-${dia}`;
}

export function DataAtualEntrada(): string {
  return FormatarDataEntrada(new Date());
}

export function formatName(name?: string | null): string {
  if (!name) return "Nome não informado";

  const [firstName, prefixLastName] = name.split(".");
  const lastName = prefixLastName?.split("@")[0] ?? "";
  return `${firstName.charAt(0).toUpperCase() + firstName.slice(1)} ${lastName.charAt(0).toUpperCase() + lastName.slice(1)}`;
}

export async function timer(ms: number): Promise<void> {
  return new Promise((res) => setTimeout(res, ms));
}

export function FormatDateTime(dateString?: string | null): string {
  if (!dateString) return "--/--/---- - --:--";

  if (TIMEZONE_PATTERN.test(dateString)) {
    const date = new Date(dateString);

    if (!Number.isNaN(date.getTime())) {
      const day = String(date.getDate()).padStart(2, "0");
      const month = String(date.getMonth() + 1).padStart(2, "0");
      const year = date.getFullYear();
      const hour = String(date.getHours()).padStart(2, "0");
      const minute = String(date.getMinutes()).padStart(2, "0");

      return `${day}/${month}/${year} - ${hour}:${minute}`;
    }
  }

  const dateMatch = dateString.match(DATE_PART_PATTERN);
  const timeMatch = dateString.match(TIME_PART_PATTERN);

  if (!dateMatch || !timeMatch) return FormatDate(dateString);

  const [, year, month, day] = dateMatch;
  const [, hour, minute] = timeMatch;
  return `${day}/${month}/${year} - ${hour}:${minute}`;
}
