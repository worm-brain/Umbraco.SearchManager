import { fileURLToPath } from "node:url";

/** The Umbraco majors with sample sites (ADR 0024 adds 19). */
const MAJORS = [17, 18, 19] as const;

/** An Umbraco major with sample sites. */
export type Major = (typeof MAJORS)[number];

/** One sample site the e2e suite runs against. */
export interface E2eSite {
  /** Playwright project name. */
  name: "site17" | "site18" | "search17" | "search18" | "site19";
  /** Umbraco major the site is built for (`-p:UmbracoMajor`). */
  major: Major;
  /** Whether the site has Umbraco Search (with the adapter package on 17 and 18; built in on 19). */
  umbracoSearch: boolean;
  /**
   * Whether the site has Umbraco's built-in Examine indexes (ExternalIndex and the rest). Umbraco 19
   * removed them (ADR 0024), so its site runs only the `*.umbraco-search.spec.ts` specs.
   */
  coreExamine: boolean;
  /** HTTPS port; the backoffice login refuses plain HTTP. */
  port: number;
  baseURL: string;
  /** The site's project folder; `dotnet run` uses it as the content root. */
  projectDir: string;
}

const repoRoot = fileURLToPath(new URL("../../../../../", import.meta.url));

/**
 * Default e2e ports, clear of the sample sites' own launch ports (44380-44384), so a site left
 * running for manual work is never reused by accident. `E2E_<NAME>_PORT` overrides one.
 */
const DEFAULT_PORTS = { site17: 44390, site18: 44391, search17: 44392, search18: 44393, site19: 44394 } as const;

function port(name: E2eSite["name"]): number {
  const override = process.env[`E2E_${name.toUpperCase()}_PORT`];
  return override ? Number(override) : DEFAULT_PORTS[name];
}

function site(major: 17 | 18, umbracoSearch: boolean): E2eSite {
  const name = umbracoSearch ? (`search${major}` as const) : (`site${major}` as const);
  return {
    name,
    major,
    umbracoSearch,
    coreExamine: true,
    port: port(name),
    baseURL: `https://localhost:${port(name)}`,
    projectDir: `${repoRoot}samples/SearchManager.${umbracoSearch ? "SearchSite" : "Site"}${major}`,
  };
}

/** Umbraco 19's one site: Umbraco Search is part of Umbraco, and core Examine is gone. */
function site19(): E2eSite {
  return {
    name: "site19",
    major: 19,
    umbracoSearch: true,
    coreExamine: false,
    port: port("site19"),
    baseURL: `https://localhost:${port("site19")}`,
    projectDir: `${repoRoot}samples/SearchManager.Site19`,
  };
}

/**
 * The sites this run covers. `E2E_SITES` is a comma list of majors (`19`, `17,18`; every major by
 * default). 17 and 18 each bring a plain site and an Umbraco Search site; 19 brings one site. CI
 * runs one major per matrix job.
 */
export const sites: ReadonlyArray<E2eSite> = (process.env.E2E_SITES ?? MAJORS.join(","))
  .split(",")
  .map((value) => Number(value.trim()))
  .filter((major): major is Major => (MAJORS as ReadonlyArray<number>).includes(major))
  .flatMap((major) => (major === 19 ? [site19()] : [site(major, false), site(major, true)]));

/** The repository root, with a trailing separator. */
export { repoRoot };
