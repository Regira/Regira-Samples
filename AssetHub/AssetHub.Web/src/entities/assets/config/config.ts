import type { IConfig } from "@regira/modules/vue/entities"
import { useAccess } from "@/infrastructure/access"
import Entity from "../data/Entity"

// Relative to the axios baseURL, and must equal the server's [Route(...)] exactly — repeating the base here
// sends requests to /api/api/... See entities.setup → The URL contract.
const api = "/assets"

const config: IConfig = {
    id: Entity.name,
    key: "Asset",
    isComplex: true,
    //                  fields, no relations/tabs — that is fine to edit in a modal (FormModalButton). See entities.card → page vs modal.
    canWrite: () => useAccess().canWrite("Asset"), // false hides New/Edit/Delete for the signed-in user

    routePrefix: "assets",
    baseQueryParams: {},
    initialQuery: {}, // route query for the GENERATED nav link ONLY — lost on refresh/deep-link. A default sortBy or includes belongs in baseQueryParams

    overviewTitle: "assets",
    detailsTitle: "asset",
    description: "assetDescription",
    icon: "bi bi-laptop",

    defaultPageSize: 25,

    api, // every *Url below defaults to `api` when omitted; keep only the ones you override
    searchUrl: api + "/search", // counted search endpoint — the overview pages through it (every controller exposes /search)
}

export default config
